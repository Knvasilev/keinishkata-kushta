// A lazy image may fail after first paint, or before this deferred enhancement runs.
for (const image of document.querySelectorAll(".place-media img")) {
    const showFallback = () => {
        image.hidden = true;
        image.parentElement.querySelector(".place-photo-fallback").hidden = false;
        const caption = image.parentElement.querySelector(".place-photo-caption");
        if (caption) caption.hidden = true;
    };
    image.addEventListener("error", showFallback, { once: true });
    if (image.complete && image.naturalWidth === 0) showFallback();
}
