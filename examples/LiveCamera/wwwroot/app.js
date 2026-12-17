const $ = id => document.getElementById(id);
const video = $('video'), overlay = $('overlay'), status = $('status');
const askButton = $('ask').querySelector('button');
let stream = null, run = 0, audio = null;

$('toggle').onclick = () => stream ? stop() : start();

async function start() {
  $('toggle').disabled = true;
  try {
    stream = await navigator.mediaDevices.getUserMedia({ video: { width: { ideal: 1280 }, facingMode: 'environment' } });
    video.srcObject = stream;
    await video.play();
    for (const track of stream.getTracks()) {
      // Unplugged or permission revoked: stop paying to scan a dead feed.
      track.addEventListener('ended', () => {
        stop(false);
        status.textContent = 'The camera disconnected.';
      });
    }
  } catch (error) {
    status.textContent = `Camera unavailable: ${error.message}`;
    stop(false);
    return;
  } finally {
    $('toggle').disabled = false;
  }
  $('toggle').textContent = 'Stop camera';
  askButton.disabled = false;
  scanLoop(++run);
}

function stop(clearStatus = true) {
  run++;
  stream?.getTracks().forEach(track => track.stop());
  stream = null;
  video.srcObject = null;
  $('toggle').textContent = 'Start camera';
  askButton.disabled = true;
  draw([]);
  if (clearStatus) status.textContent = '';
}

// A small JPEG keeps each message under the Gateway's 256 KB limit.
function grabFrame() {
  const canvas = document.createElement('canvas');
  canvas.width = 640;
  canvas.height = Math.round(640 * video.videoHeight / video.videoWidth);
  canvas.getContext('2d').drawImage(video, 0, 0, canvas.width, canvas.height);
  return canvas.toDataURL('image/jpeg', 0.8).split(',')[1];
}

async function post(url, body) {
  const response = await fetch(url, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) });
  const json = await response.json().catch(() => ({}));
  if (!response.ok) throw new Error(json.detail ?? `HTTP ${response.status}`);
  return json;
}

async function scanLoop(current) {
  let failures = 0;
  status.textContent = 'Looking…';
  while (current === run) {
    if (!document.hidden) {
      try {
        const { elements } = await post('/api/scan', { frame: grabFrame() });
        if (current !== run) return;
        draw(elements);
        failures = 0;
        status.textContent = elements.length ? `${elements.length} elements` : 'Nothing identified';
      } catch (error) {
        if (current !== run) return;
        status.textContent = error.message;
        if (++failures === 3) {
          stop(false);
          status.textContent = `Stopped after 3 failures: ${error.message}`;
          return;
        }
      }
    }
    await new Promise(resolve => setTimeout(resolve, 1000));
  }
}

function draw(elements) {
  overlay.width = video.videoWidth || 640;
  overlay.height = video.videoHeight || 360;
  const context = overlay.getContext('2d');
  context.lineWidth = overlay.width / 320;
  context.font = `${overlay.width / 45}px system-ui`;
  context.textBaseline = 'top';
  for (const { label, box_2d: [top, left, bottom, right] } of elements) {
    const x = left / 1000 * overlay.width, y = top / 1000 * overlay.height;
    context.strokeStyle = '#3ee07f';
    context.strokeRect(x, y, (right - left) / 1000 * overlay.width, (bottom - top) / 1000 * overlay.height);
    context.fillStyle = '#3ee07f';
    context.fillRect(x, y, context.measureText(label).width + 12, overlay.width / 35);
    context.fillStyle = '#000';
    context.fillText(label, x + 6, y + 3);
  }
  $('elements').replaceChildren(...elements.map(element => {
    const item = document.createElement('li');
    item.textContent = element.label;
    return item;
  }));
}

function play(chunks) {
  const bytes = chunks.flatMap(chunk => [...atob(chunk)].map(c => c.charCodeAt(0)));
  if (bytes.length < 2) return;
  const samples = new Int16Array(new Uint8Array(bytes.slice(0, bytes.length & ~1)).buffer);
  const buffer = audio.createBuffer(1, samples.length, 24000);
  buffer.getChannelData(0).set(Float32Array.from(samples, sample => sample / 32768));
  const source = audio.createBufferSource();
  source.buffer = buffer;
  source.connect(audio.destination);
  source.start();
}

$('ask').onsubmit = async event => {
  event.preventDefault();
  audio ??= new AudioContext(); // Must be created during the click.
  askButton.disabled = true;
  $('answer').textContent = 'Thinking…';
  try {
    const answer = await post('/api/ask', { frame: grabFrame(), question: $('question').value });
    $('answer').textContent = answer.text;
    play(answer.audio);
  } catch (error) {
    $('answer').textContent = error.message;
  } finally {
    askButton.disabled = !stream;
  }
};
