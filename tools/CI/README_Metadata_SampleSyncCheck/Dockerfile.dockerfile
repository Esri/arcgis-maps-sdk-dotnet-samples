FROM alpine:3.12
LABEL author="Hamish Duff <hduff@esri.com>"
ENV PYTHONUNBUFFERED=1
# Add scripts for the check.
ADD entry.py /entry.py
ADD samplesync_change_checker.py /samplesync_change_checker.py
# Install dependencies.
RUN echo "**** Install Python ****" && \
    apk add --no-cache python3 py3-pip && \
    pip3 install --no-cache-dir python-slugify && \
    if [ ! -e /usr/bin/python ]; then ln -sf python3 /usr/bin/python ; fi
ENTRYPOINT ["python3", "/entry.py"]