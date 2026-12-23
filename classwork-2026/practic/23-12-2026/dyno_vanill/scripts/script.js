const canvas = document.querySelector('canvas');
const ctx = canvas.getContext('2d');
const score = document.querySelector('#score');
const hint = document.querySelector('#hint');

let running = false;
let points = 0;
let rockX = 640;
let height = 0;
let speedY = 0;
let tick = 0;

function loadImage(name) {
    const image = new Image();
    image.src = 'images/' + name + '.png';
    return image;
}

const dino = [loadImage('dino1'), loadImage('dino2'), loadImage('dino3')];
const rock = loadImage('rock');
const sky = loadImage('sky');
const ground = loadImage('ground');

function draw() {
    const frame = Math.floor(tick / 6) % 3;
    ctx.drawImage(sky, 0, 0);
    ctx.drawImage(ground, -(tick * 4 % 40), 200);
    ctx.drawImage(rock, rockX, 170);
    ctx.drawImage(dino[frame], 44, 152 - height);
}

function jump() {
    if (!running) {
        running = true;
        points = tick = height = 0;
        rockX = 640;
        score.textContent = 'Очки: 0';
        hint.textContent = 'Перепрыгивай камни пробелом или касанием';
    }
    if (height === 0) speedY = 14;
}

function update() {
    if (!running) return;

    tick++;
    rockX -= 4;
    height += speedY;
    speedY--;
    if (height <= 0) {
        height = 0;
        speedY = 0;
    }

    if (rockX + 30 < 0) {
        rockX = 640;
        points++;
        score.textContent = 'Очки: ' + points;
    }

    if (rockX < 96 && rockX + 30 > 60 && height < 30) {
        running = false;
        hint.textContent = 'Игра окончена! Пробел или касание — заново';
    }
    draw();
}

document.addEventListener('keydown', event => {
    if (event.code === 'Space') {
        event.preventDefault();
        if (!event.repeat) jump();
    }
});
canvas.addEventListener('pointerdown', jump);

window.addEventListener('load', draw);
setInterval(update, 1000 / 60);
