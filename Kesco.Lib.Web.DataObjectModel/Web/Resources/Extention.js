
//window.open = function (open) {
//    return function (url, name, features) {
//        alert(url + " -> " + name + ' -> ' + features);
//        name = name || "_blank";
//        return open.call(window, url, name, features);
//    };
//} (window.open);

function kesco_simpleWindowOpen(url, target, features) {
    var link = document.createElement('a');
    link.setAttribute('href', url);
    link.setAttribute('target', target || "_blank");
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}