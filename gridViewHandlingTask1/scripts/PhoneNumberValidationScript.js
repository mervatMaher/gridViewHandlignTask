function LimitLength(el, max) {
    if (el.value.length > max) {
        el.value = el.value.slice(0, max)
    }
}

function allowOnlyNumbers(e) {
 
    const key = e.key;
    const input = e.target;


    if (key === "+" && input.selectionStart === 0 && !input.value.includes("+")) {
        return true;
    }

    if (/^[0-9]/.test(key)) {
        return true;
    }

    e.preventDefault();
    return false;

}

