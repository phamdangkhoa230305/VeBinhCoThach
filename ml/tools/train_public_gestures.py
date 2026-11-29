"""Fit the public-data baseline while keeping the topology of the ink on the canvas."""
import argparse
import json
from pathlib import Path

import numpy as np
import tensorflow as tf

from train import LABELS, load


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', required=True, type=Path)
    parser.add_argument('--epochs', type=int, default=48)
    args = parser.parse_args()
    tf.keras.utils.set_random_seed(42)
    x, y = load('train')
    vx, vy = load('validation')
    layers = tf.keras.layers
    model = tf.keras.Sequential([
        tf.keras.Input(shape=(64, 64, 1)),
        layers.RandomFlip('horizontal_and_vertical'),
        layers.RandomRotation(.075, fill_mode='constant'),
        layers.RandomTranslation(.055, .055, fill_mode='constant'),
        layers.RandomZoom(.1, fill_mode='constant'),
        layers.Conv2D(24, 5, padding='same', activation='relu'), layers.MaxPooling2D(),
        layers.Conv2D(36, 3, padding='same', activation='relu'), layers.MaxPooling2D(),
        layers.Conv2D(48, 3, padding='same', activation='relu'), layers.MaxPooling2D(),
        layers.Flatten(), layers.Dense(56, activation='relu'), layers.Dropout(.24),
        layers.Dense(4, activation='softmax'),
    ])
    model.compile(optimizer='adam', loss='sparse_categorical_crossentropy', metrics=['accuracy'])
    history = model.fit(x, y, validation_data=(vx, vy), epochs=args.epochs, batch_size=32, verbose=2,
                        callbacks=[tf.keras.callbacks.EarlyStopping(patience=9, restore_best_weights=True)])
    scores = model.predict(vx, verbose=0)
    guesses = scores.argmax(axis=1)
    confidence = scores.max(axis=1)
    invalid = vy == 3
    valid = ~invalid
    options = []
    for threshold in np.arange(.50, 1.00, .025):
        accepted = (confidence >= threshold) & (guesses != 3)
        options.append((float(threshold), int(np.sum(accepted & valid & (guesses == vy))),
                        int(np.sum(accepted & invalid)), int(np.sum(accepted & valid & (guesses != vy)))))
    eligible = [option for option in options if option[2]/sum(invalid) <= .05 and option[3] == 0]
    if eligible:
        threshold, correct, wrong_invalid, wrong_valid = max(eligible, key=lambda result: (result[1], result[0]))
    else:
        threshold = 1.01
        correct = wrong_invalid = wrong_valid = 0
    validation = {
        'samples': len(vy), 'accuracy': float(np.mean(guesses == vy)), 'threshold': round(threshold, 3),
        'invalidSent': int(sum(invalid)), 'invalidAccepted': wrong_invalid,
        'validSent': int(sum(valid)), 'validCorrectlyAccepted': correct, 'validWronglyAccepted': wrong_valid,
    }
    args.output.mkdir(parents=True, exist_ok=True)
    model.save(args.output/'gesture.keras')
    metadata = {'version': 'gesture-public-v1', 'labels': LABELS, 'inputShape': [64,64,1],
                'confidenceThreshold': threshold, 'thresholdStatus': 'Tuned on held-out public validation subjects',
                'preprocessing': 'dark strokes; white/transparent background; crop/pad; grayscale ink 0..1',
                'dataset': 'public-gesture-v1', 'androidSamples': False}
    for name, body in [('metadata', metadata), ('validation', validation), ('training-history', history.history)]:
        (args.output/(name+'.json')).write_text(json.dumps(body, indent=2)+'\n', encoding='utf-8')
    print(json.dumps(validation))


if __name__ == '__main__':
    main()
