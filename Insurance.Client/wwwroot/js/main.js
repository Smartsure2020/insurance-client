window.scrollToOption = (container, selectedIndex) => {
    const options = container.querySelectorAll('.option-button');
    const selectedOption = options[selectedIndex];
    if (selectedOption) {
        container.scrollTop = selectedOption.offsetTop - container.offsetTop;
    }
};

// Wizards

function shiftProposalWizard() {

    let form1 = document.getElementById("Form1");
    let form2 = document.getElementById("Form2");
    let form3 = document.getElementById("Form3");

    const next1 = document.getElementById("next1");
    const next2 = document.getElementById("next2");
    const prev1 = document.getElementById("prev1");
    const prev2 = document.getElementById("prev2");

    let progress = document.getElementById("progress");

    next1.onclick = () => {
        form1.style.left = "-2500px";
        form2.style.left = "40px";
        progress.style.width = "66%";
    }

    prev1.onclick = () => {
        form1.style.left = "40px";
        form2.style.left = "2500px";
        progress.style.width = "33%";
    }

    next2.onclick = () => {
        form2.style.left = "-2500px";
        form3.style.left = "40px";
        progress.style.width = "100%";
    }

    prev2.onclick = () => {
        form2.style.left = "40px";
        form3.style.left = "2500px";
        progress.style.width = "66%";
    }
}

// File
function base64ToArrayBuffer(base64) {
    var binaryString = window.atob(base64);
    var binaryLen = binaryString.length;
    var bytes = new Uint8Array(binaryLen);
    for (var i = 0; i < binaryLen; i++) {
        var ascii = binaryString.charCodeAt(i);
        bytes[i] = ascii;
    }
    return bytes;
}

function saveByteArray(reportName, byte, contentType) {
    var blob = new Blob([byte], { type: contentType });
    var link = document.createElement('a');
    link.href = window.URL.createObjectURL(blob);
    var fileName = reportName;
    link.download = fileName;
    link.click();
};

function generateFile(fileName, data, contentType) {
    var sampleArr = base64ToArrayBuffer(data);
    saveByteArray(fileName, sampleArr, contentType);
}
