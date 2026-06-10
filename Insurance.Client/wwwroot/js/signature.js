let canvas;
let ctx;
let writingMode = false;
let lastX;
let lastY;

function initSignature() {
    canvas = document.getElementById('sign_pad');
    ctx = canvas.getContext('2d');
    ctx.lineWidth = 1;
    ctx.lineJoin = ctx.lineCap = 'round';
    ctx.imageSmoothingEnabled = false;

    canvas.addEventListener('pointerdown', handlePointerDown, { passive: true });
    canvas.addEventListener('pointerup', handlePointUp, { passive: true });
    canvas.addEventListener('pointermove', handlePointerMove, { passive: true });
}

function saveSignature() {
    return canvas.toDataURL("image/png", 1.0);
}

function clearSignaturePad() {
    ctx.clearRect(0, 0, canvas.width, canvas.height);
}

function getTargetPosition(event) {
    return {
        x: event.clientX - event.target.getBoundingClientRect().x,
        y: event.clientY - event.target.getBoundingClientRect().y
    };
}

function handlePointerMove(event) {
    if (!writingMode) return;

    const { x, y } = getTargetPosition(event);
    ctx.beginPath();
    ctx.moveTo(lastX, lastY);
    ctx.lineTo(x, y);
    ctx.stroke();
    lastX = x;
    lastY = y;
}

function handlePointUp() {
    writingMode = false;
}

const handlePointerDown = (event) => {
    writingMode = true;
    const { x, y } = getTargetPosition(event);
    drawDot(x, y);
};

function drawDot(x, y) {
    ctx.beginPath();
    ctx.arc(x, y, ctx.lineWidth / 2, 0, Math.PI * 2);
    ctx.fill();
    ctx.closePath();
}