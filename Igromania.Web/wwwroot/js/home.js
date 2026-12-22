try {
    var screenOrientation = window.screen.orientation;
    screenOrientation.lock('portrait').then(function () {
        console.log('screen is locked');
    }).catch(function (e) {
        console.log(e.message);
    });
} catch {
    console.log('orientation api not supported!');
}

console.log(
    '%c Знаешь как сделать лучше, пиши нам feedback@kanobu.ru',
    'background: #222; color: #bada55'
);

window.onload = function () {
    try {
        const html = document.querySelector('html');
        if (html) {
            // html.classList.remove('no-styles');
        }
    } catch (error) {
        console.error(error);
    }
};
