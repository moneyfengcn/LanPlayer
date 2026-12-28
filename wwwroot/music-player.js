(() => {
    function startTrack(button) {
        const audio = document.getElementById("music-player");
        const status = document.getElementById("player-status");
        if (!audio || !status) {
            return;
        }

        if (audio.dataset.playerEventsBound !== "true") {
            audio.dataset.playerEventsBound = "true";
            audio.addEventListener("error", () => {
                const code = audio.error?.code;
                status.textContent = code === MediaError.MEDIA_ERR_DECODE
                    || code === MediaError.MEDIA_ERR_SRC_NOT_SUPPORTED
                    ? "音频文件无法解码，可能是浏览器不支持该编码。"
                    : "音频加载失败，请检查文件是否存在或服务器连接。";
            });

            audio.addEventListener("playing", () => {
                status.textContent = "";
            });

            audio.addEventListener("ended", () => {
                const buttons = Array.from(document.querySelectorAll("button[data-stream-url]"));
                const currentIndex = buttons.findIndex(button => button.dataset.trackId === audio.dataset.trackId);
                if (currentIndex < 0 || buttons.length < 2) {
                    return;
                }

                const nextButton = buttons[(currentIndex + 1) % buttons.length];
                startTrack(nextButton);
                nextButton.click();
            });
        }

        audio.src = button.dataset.streamUrl;
        audio.dataset.trackId = button.dataset.trackId;
        status.textContent = "";

        audio.play().catch(error => {
            if (error.name === "NotAllowedError") {
                status.textContent = "浏览器阻止了自动播放，请点击播放器上的播放按钮。";
            } else if (error.name === "NotSupportedError") {
                status.textContent = "当前浏览器不支持此音频格式或编码。";
            } else {
                status.textContent = "无法播放此文件，请检查文件是否有效以及服务器连接。";
            }
        });
    }

    document.addEventListener("click", event => {
        if (!event.isTrusted || !(event.target instanceof Element)) {
            return;
        }

        const button = event.target.closest("button[data-stream-url]");
        if (button) {
            startTrack(button);
        }
    });
})();
