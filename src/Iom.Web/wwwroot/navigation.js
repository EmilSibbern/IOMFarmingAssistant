// The browser handles Escape, outside clicks and focus return.
// Client-side navigation keeps the header mounted, so dismiss on selection too.
document.addEventListener("click", event => {
    event.target.closest(".nav-links a")?.closest(".nav-links").hidePopover();
});

document.addEventListener("focusin", event => {
    const menu = document.querySelector(".nav-links:popover-open");
    if (menu && !menu.parentElement.contains(event.target)) menu.hidePopover();
});
