"""Pure recognition/UX decisions. Does not cast spells or change cooldown state."""
import math

LABELS = ["meteor", "wind", "barrier"]
SPELL_NAMES = {"meteor": "Thiên Thạch", "wind": "Bão Gió", "barrier": "Kết Giới"}
INVALID_MESSAGE = "Ký hiệu không hợp lệ. Vui lòng vẽ lại."


def _decision(status, message, spell=None, request_cast=False, keep_open=True, reason=None):
    return {
        "status": status, "message": message, "spell": spell,
        "shouldRequestCast": request_cast, "keepDrawingOpen": keep_open,
        "canClearAndRedraw": keep_open, "consumeCooldown": False,
        "cooldownPolicy": "Start cooldown only after the game confirms a successful cast.",
        "reason": reason,
    }


def service_failure():
    return _decision("service_error", "Chưa thể nhận dạng. Vui lòng thử lại.", reason="serviceUnavailable")


def resolve_prediction(prediction, confidence_threshold, ready_spells=None):
    """Use only an actual model/API prediction. Missing/malformed results fail closed.

    ready_spells must come from live game state. None means readiness has not been
    checked, so this function cannot request a cast. This function mutates nothing.
    """
    if not isinstance(prediction, dict) or prediction.get("modelVersion") is None:
        return service_failure()
    label = prediction.get("label")
    confidence = prediction.get("confidence")
    accepted = prediction.get("accepted")
    if (label not in LABELS or type(accepted) is not bool or
            isinstance(confidence, bool) or not isinstance(confidence, (int, float)) or
            not math.isfinite(confidence) or not 0 <= confidence <= 1):
        return service_failure()
    if (isinstance(confidence_threshold, bool) or not isinstance(confidence_threshold, (int, float)) or
            not math.isfinite(confidence_threshold) or not 0 <= confidence_threshold <= 1.01):
        return service_failure()
    if not accepted or confidence < confidence_threshold:
        return _decision("invalid", INVALID_MESSAGE, reason="lowConfidenceOrRejected")
    if ready_spells is None:
        return _decision("recognized", "Đã nhận dạng " + SPELL_NAMES[label] + ".",
                         spell=label, reason="requiresLiveGameReadinessCheck")
    if label not in ready_spells:
        return _decision("not_ready", "Kỹ năng chưa sẵn sàng.", spell=label, reason="cooldownOrGameState")
    return _decision("ready", "Sẵn sàng dùng " + SPELL_NAMES[label] + ".",
                     spell=label, request_cast=True, keep_open=False, reason="requestGameCast")


def recognize_png(model, metadata, png_bytes, ready_spells=None):
    """Run the supplied real model on a PNG. Does not load/imitate a missing model."""
    if model is None or not isinstance(metadata, dict) or metadata.get("labels") != LABELS:
        return service_failure()
    threshold = metadata.get("confidenceThreshold")
    if (isinstance(threshold, bool) or not isinstance(threshold, (int, float)) or
            not math.isfinite(threshold) or not 0 <= threshold <= 1.01):
        return service_failure()
    version = metadata.get("version")
    if not isinstance(version, str) or not version:
        return service_failure()
    try:
        from preprocessing import preprocess_png
        x = preprocess_png(png_bytes)
    except ValueError as error:
        if str(error) == "The drawing is empty.":
            return _decision("empty", "Bạn chưa vẽ ký hiệu. Vui lòng vẽ lại.", reason="emptyDrawing")
        return _decision("invalid_input", "Không đọc được ảnh. Vui lòng vẽ lại.", reason="invalidPng")
    try:
        import numpy as np
        scores = np.asarray(model(x[None, ...], training=False))
        if (scores.shape != (1, 3) or not np.isfinite(scores).all() or
                np.any(scores < 0) or np.any(scores > 1) or not np.isclose(scores.sum(), 1, atol=.001)):
            return service_failure()
        index = int(scores[0].argmax())
        confidence = float(scores[0, index])
        label = LABELS[index]
        prediction = {"label": label, "confidence": confidence,
                      "accepted": bool(confidence >= threshold),
                      "modelVersion": version}
        decision = resolve_prediction(prediction, threshold, ready_spells)
        decision["prediction"] = prediction
        return decision
    except Exception:
        return service_failure()
