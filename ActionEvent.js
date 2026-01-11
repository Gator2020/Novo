document.write("<h1> Welcome </h1>");

let event = new MouseEvent("click", {
    bubbles: true,
    cancelable: true,
    view: window,
});
var myEv = new CustomEvent(InvokeMethod());
document.body.addEventListener("click", myEv);
const XHR = new XMLHttpRequest();
XHR.open("GET", window.location);
var Post = InvokeMethod();
XHR.send(Post);
document.body.dispatchEvent(event);
function InvokeMethod()
{
    setTimeout(() => { window.location.href = "http://localhost:443/"; alert('disconection'); },);

}