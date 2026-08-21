window.nexaScroll = {
    scrollRow: function (element, direction) {
        if (!element) {
            return;
        }
        var amount = element.clientWidth * 0.8 * direction;
        element.scrollBy({ left: amount, behavior: 'smooth' });
    }
};
