FROM python:3.10-slim
ENV PYTHONUNBUFFERED=1 PYTHONDONTWRITEBYTECODE=1 DATA_PATH=/data/progress.sqlite3 MODEL_DIR=/models
WORKDIR /service
COPY requirements.lock.txt ./requirements.lock.txt
RUN --mount=type=bind,from=python-wheels,target=/wheelhouse,ro pip install --no-index --find-links=/wheelhouse -r requirements.lock.txt
ARG WITH_MODEL=1
COPY requirements-model.txt ./requirements-model.txt
RUN --mount=type=bind,from=python-wheels,target=/wheelhouse,ro if [ "$WITH_MODEL" = "1" ]; then pip install --no-index --find-links=/wheelhouse -r requirements-model.txt; fi
RUN groupadd -g 10001 game && useradd -u 10001 -g game -m game && mkdir /data /models && chown game:game /data /models
COPY --chown=game:game app ./app
USER game
EXPOSE 8000
HEALTHCHECK --interval=20s --timeout=5s --start-period=15s CMD python -c "import urllib.request; urllib.request.urlopen('http://127.0.0.1:8000/health',timeout=3)"
CMD ["uvicorn", "app.main:app", "--host", "0.0.0.0", "--port", "8000"]
