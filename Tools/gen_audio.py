# -*- coding: utf-8 -*-
"""
Chrono Defense — gerador de áudio procedural (Bloco 4, 03/12/2026).
Sintetiza por código todos os efeitos e as duas músicas provisórias do jogo (nada baixado da internet), no estilo
"pré-história": tambores, madeira, pedra, sopros e sinos simples. Saída: WAV mono 16 bits 22050 Hz em
Assets/_ChronoDefense/Resources/Audio/ (o Unity converte para Vorbis/ADPCM; ver Editor/AudioImportRules.cs).

Uso:  python Tools/gen_audio.py            (precisa de numpy)
Para trocar por áudio profissional depois: mesmo nome de arquivo na mesma pasta (ver replica/AUDIO_PEDIDOS.md).
"""
import os, sys, wave
import numpy as np

SR = 22050
RNG = np.random.default_rng(1203)
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', '_ChronoDefense', 'Resources', 'Audio')
if len(sys.argv) > 1: OUT = sys.argv[1]


def t_axis(sec): return np.arange(int(SR * sec)) / SR
def env_exp(n, decay): return np.exp(-np.arange(n) / SR / decay)
def adsr(n, a=0.005, d=0.05, s=0.6, r=0.1):
    e = np.ones(n) * s
    na, nd, nr = int(a * SR), int(d * SR), int(r * SR)
    na = max(na, 1)
    e[:na] = np.linspace(0, 1, na)
    if nd: e[na:na + nd] = np.linspace(1, s, min(nd, max(0, n - na)))[: max(0, min(nd, n - na))]
    if nr and nr < n: e[-nr:] *= np.linspace(1, 0, nr)
    return e
def noise(n): return RNG.uniform(-1, 1, n)
def lowpass(x, cutoff):
    """filtro de 1 polo (cutoff pode ser vetor = varredura)"""
    c = np.broadcast_to(np.asarray(cutoff, dtype=float), x.shape)
    a = 1 - np.exp(-2 * np.pi * c / SR)
    y = np.empty_like(x); acc = 0.0
    for i in range(len(x)):
        acc += a[i] * (x[i] - acc); y[i] = acc
    return y
def highpass(x, cutoff): return x - lowpass(x, cutoff)
def bandpass(x, lo, hi): return highpass(lowpass(x, hi), lo)
def sine(f, sec, phase=0.0):
    f = np.broadcast_to(np.asarray(f, dtype=float), (int(SR * sec),))
    return np.sin(2 * np.pi * np.cumsum(f) / SR + phase)
def saw(f, sec):
    f = np.broadcast_to(np.asarray(f, dtype=float), (int(SR * sec),))
    ph = np.cumsum(f) / SR
    return 2 * (ph - np.floor(ph + 0.5))
def tri(f, sec): return 2 * np.abs(saw(f, sec)) - 1
def pad_to(x, n): return np.pad(x, (0, max(0, n - len(x))))[:n]
def mix(*parts):
    n = max(len(p) for p in parts)
    return sum(pad_to(p, n) for p in parts)
def at(x, sec, total):
    out = np.zeros(int(SR * total)); i = int(SR * sec)
    seg = x[: max(0, len(out) - i)]; out[i:i + len(seg)] += seg
    return out
def norm(x, peak=0.89):
    m = np.max(np.abs(x)) or 1.0
    return x / m * peak
def fade(x, fin=0.002, fout=0.01):
    x = x.copy(); a, b = int(fin * SR), int(fout * SR)
    if a: x[:a] *= np.linspace(0, 1, a)
    if b: x[-b:] *= np.linspace(1, 0, b)
    return x
def write(name, x, peak=0.89):
    x = fade(norm(x, peak))
    os.makedirs(OUT, exist_ok=True)
    path = os.path.join(OUT, name + '.wav')
    with wave.open(path, 'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR)
        w.writeframes((np.clip(x, -1, 1) * 32767).astype('<i2').tobytes())
    print(f'{name:22s} {len(x) / SR:5.2f} s')

# ---------------------------------------------------------------- instrumentos
def drum(freq=80, sec=0.45, punch=2.2, decay=0.16, noise_amt=0.25):
    n = int(SR * sec); t = np.arange(n) / SR
    f = freq * (1 + punch * np.exp(-t / 0.03))
    body = sine(f, sec) * env_exp(n, decay)
    skin = lowpass(noise(n), 1800) * env_exp(n, 0.03) * noise_amt
    return body + skin
def woodblock(freq=900, sec=0.08):
    n = int(SR * sec)
    return (sine(freq, sec) + 0.5 * sine(freq * 2.7, sec)) * env_exp(n, 0.018) + 0.3 * bandpass(noise(n), 1500, 5000) * env_exp(n, 0.006)
def shaker(sec=0.09):
    n = int(SR * sec)
    return bandpass(noise(n), 4000, 9000) * adsr(n, 0.01, 0.03, 0.3, 0.05)
def flute(freq, sec, vib=5.0):
    n = int(SR * sec); t = np.arange(n) / SR
    f = freq * (1 + 0.006 * np.sin(2 * np.pi * vib * t) * np.clip(t / 0.25, 0, 1))
    tone = sine(f, sec) + 0.18 * sine(f * 2, sec) + 0.06 * sine(f * 3, sec)
    breath = bandpass(noise(n), freq, freq * 4) * 0.08
    return (tone + breath) * adsr(n, 0.06, 0.1, 0.8, min(0.15, sec * 0.4))
def pluck(freq, sec=0.5):
    """Karplus-Strong (corda de arco/lira)"""
    n = int(SR * sec); p = max(2, int(SR / freq))
    buf = noise(p); out = np.zeros(n)
    for i in range(n):
        out[i] = buf[i % p]
        buf[i % p] = 0.5 * (buf[i % p] + buf[(i + 1) % p]) * 0.996
    return out
def horn(freq, sec):
    n = int(SR * sec)
    s = saw(freq * (1 + 0.003 * np.sin(2 * np.pi * 4.5 * np.arange(n) / SR)), sec)
    return lowpass(s, np.linspace(500, 1600, n)) * adsr(n, 0.08, 0.2, 0.75, 0.25)
def bell(freq, sec):
    n = int(SR * sec)
    parts = [(1, 1, 0.9), (2.76, 0.5, 0.5), (5.4, 0.25, 0.3), (8.93, 0.12, 0.2)]
    return sum(a * sine(freq * r, sec) * env_exp(n, sec * d) for r, a, d in parts)

# ---------------------------------------------------------------- efeitos
def sfx():
    write('SFX_Click', woodblock(1100, 0.07), 0.7)
    n = int(SR * 0.22)
    write('SFX_ThrowSpear', bandpass(noise(n), 400, np.linspace(1200, 4200, n)) * adsr(n, 0.02, 0.05, 0.7, 0.12), 0.6)
    n = int(SR * 0.32)
    creak = sine(np.linspace(180, 120, n), 0.32) * env_exp(n, 0.05) * 0.4
    write('SFX_ThrowStone', bandpass(noise(n), 150, np.linspace(600, 2000, n)) * adsr(n, 0.03, 0.08, 0.6, 0.15) + creak, 0.6)
    n = int(SR * 0.55)
    thud = drum(55, 0.55, 3.0, 0.14, 0.2)
    crunch = bandpass(noise(n), 300, 3000) * env_exp(n, 0.09) * 0.7
    gravel = sum(at(bandpass(noise(int(SR * 0.03)), 1500, 6000) * env_exp(int(SR * 0.03), 0.008), RNG.uniform(0.05, 0.4), 0.55) for _ in range(9)) * 0.5
    write('SFX_ImpactStone', thud + crunch + gravel)
    write('SFX_ImpactOrb', mix(bell(1320, 0.45) * 0.6, bell(1980, 0.35) * 0.4, bandpass(noise(int(SR * 0.3)), 3000, 8000) * env_exp(int(SR * 0.3), 0.06) * 0.3), 0.7)
    n = int(SR * 0.22)
    write('SFX_EnemyDeath', sine(np.linspace(260, 70, n), 0.22) * env_exp(n, 0.07) + lowpass(noise(n), 900) * env_exp(n, 0.04) * 0.6, 0.6)
    write('SFX_Coin', mix(bell(1760, 0.3), at(bell(2349, 0.35), 0.07, 0.42)), 0.6)
    write('SFX_Build', mix(woodblock(420, 0.12) * 1.2, drum(90, 0.3, 1.5, 0.08, 0.3) * 0.7, at(bell(1175, 0.4) * 0.5, 0.08, 0.5)), 0.75)
    notes = [523, 659, 784, 1046]
    write('SFX_Upgrade', sum(at(bell(f, 0.5) * (0.6 + 0.1 * i), 0.07 * i, 0.8) for i, f in enumerate(notes)) + at(bandpass(noise(int(SR * 0.4)), 4000, 9000) * env_exp(int(SR * 0.4), 0.1) * 0.25, 0.2, 0.8), 0.7)
    write('SFX_Sell', sum(at(bell(f, 0.3) * 0.6, 0.06 * i, 0.55) for i, f in enumerate([1568, 1318, 1046])), 0.6)
    write('SFX_WaveStart', mix(horn(196, 0.9), at(horn(294, 0.7) * 0.8, 0.35, 1.2)) + at(drum(70, 0.5), 0.0, 1.2) + at(drum(70, 0.5), 0.35, 1.2), 0.8)
    n = int(SR * 1.5); t = np.arange(n) / SR
    roar_f = 70 + 25 * np.sin(2 * np.pi * 3 * t) + 40 * np.exp(-t / 0.4)
    roar = lowpass(saw(roar_f, 1.5) + 0.8 * noise(n), np.linspace(1400, 400, n)) * adsr(n, 0.12, 0.3, 0.8, 0.5)
    write('SFX_Boss', roar + at(drum(45, 0.8, 1.5, 0.3), 0.0, 1.5))
    write('SFX_Leak', drum(60, 0.4, 1.2, 0.12, 0.4) + at(sine(np.linspace(300, 150, int(SR * 0.25)), 0.25) * env_exp(int(SR * 0.25), 0.08) * 0.5, 0.02, 0.4), 0.8)
    fan = [392, 523, 659, 784]
    vic = sum(at(flute(f, 0.32 if i < 3 else 1.1), 0.18 * i, 2.0) for i, f in enumerate(fan))
    vic += sum(at(drum(80, 0.4, 2, 0.12), 0.18 * i, 2.0) for i in range(4)) * 0.6
    vic += at(bell(1568, 1.2) * 0.4, 0.54, 2.0)
    write('SFX_Victory', vic, 0.85)
    sad = [392, 349, 311, 262]
    dfe = sum(at(horn(f, 0.45 if i < 3 else 1.2) * 0.8, 0.4 * i, 2.4) for i, f in enumerate(sad))
    dfe += sum(at(drum(55, 0.6, 1, 0.25), 0.4 * i, 2.4) for i in range(4)) * 0.5
    write('SFX_Defeat', dfe, 0.8)
    n = int(SR * 0.9)
    whoosh = bandpass(noise(n), 300, np.linspace(800, 5000, n)) * adsr(n, 0.15, 0.2, 0.6, 0.4)
    crackle = sum(at(bandpass(noise(int(SR * 0.015)), 2000, 8000) * env_exp(int(SR * 0.015), 0.004), RNG.uniform(0.2, 0.85), 0.9) for _ in range(30)) * 0.6
    write('SFX_Skill', mix(whoosh + crackle, drum(65, 0.6, 2.5, 0.2) * 0.6), 0.8)
    write('SFX_LevelUp', sum(at(bell(f, 0.6) * 0.6, 0.06 * i, 1.0) for i, f in enumerate([784, 988, 1175, 1568, 1976])), 0.7)
    n = int(SR * 0.8)
    write('SFX_Power', bandpass(noise(n), 200, np.linspace(6000, 600, n)) * adsr(n, 0.01, 0.2, 0.5, 0.5) + drum(50, 0.8, 3, 0.25) + at(bell(880, 0.7) * 0.4, 0.05, 0.8), 0.85)

# ---------------------------------------------------------------- músicas (loops)
PENTA = [0, 2, 4, 7, 9]   # pentatônica maior
def scale_note(root_hz, degree):
    octave, idx = divmod(degree, len(PENTA))
    return root_hz * 2 ** ((PENTA[idx] + 12 * octave) / 12)

def music_menu():
    bpm = 84; beat = 60 / bpm; bars = 12; total = bars * 4 * beat
    root = 196.0  # sol
    out = np.zeros(int(SR * total))
    # tapete: quintas longas com filtro suave
    for b in range(bars):
        chord_root = root * (1 if b % 4 in (0, 1) else 2 ** (5 / 12) if b % 4 == 2 else 2 ** (7 / 12)) / 2
        for mult, amp in ((1, 0.25), (1.5, 0.18), (2, 0.12)):
            seg = tri(chord_root * mult, 4 * beat) * adsr(int(SR * 4 * beat), 0.6, 0.5, 0.8, 0.8)
            out += at(lowpass(seg, 900) * amp, b * 4 * beat, total)
    # tambor grave leve
    for k in range(bars * 4):
        if k % 2 == 0: out += at(drum(70, 0.5, 1.4, 0.18, 0.1) * 0.35, k * beat, total)
        out += at(shaker() * 0.08, k * beat + beat / 2, total)
    # flauta: frase pentatônica que se repete com variação
    phrase = [4, 5, 7, 5, 4, 2, 4, None, 2, 4, 5, 4, 2, 0, 2, None]
    for rep in range(bars // 4):
        for i, d in enumerate(phrase):
            if d is None: continue
            dur = beat * (2 if i in (6, 13) else 1)
            note = flute(scale_note(root * 2, d + (1 if rep == 1 and i in (2, 10) else 0)), dur * 0.95)
            out += at(note * 0.35, rep * 16 * beat + i * beat, total)
    write('MUS_Menu', out, 0.7)

def music_match():
    bpm = 112; beat = 60 / bpm; bars = 16; total = bars * 4 * beat
    root = 110.0  # lá
    out = np.zeros(int(SR * total))
    for k in range(bars * 4):
        tb = k * beat
        out += at(drum(62, 0.45, 2.4, 0.14, 0.25) * (0.75 if k % 4 == 0 else 0.5), tb, total)
        if k % 2 == 1: out += at(drum(140, 0.25, 1.2, 0.06, 0.5) * 0.35, tb, total)
        out += at(woodblock(780 if k % 4 != 3 else 980, 0.06) * 0.18, tb + beat / 2, total)
        out += at(shaker() * 0.07, tb + beat * 0.75, total)
    # baixo em ostinato (corda dedilhada)
    bass = [0, 0, 3, 0, 4, 3, 2, 0]
    for k in range(bars * 2):
        d = bass[k % 8]
        out += at(lowpass(pluck(scale_note(root / 2, d), beat * 1.9), 700) * 0.5, k * 2 * beat, total)
    # chamado de flauta a cada 4 compassos (a partir do 5º, para o loop respirar)
    call = [5, 7, 8, 7, 5, None, 4, 5]
    for start in range(4, bars, 4):
        for i, d in enumerate(call):
            if d is None: continue
            out += at(flute(scale_note(root * 2, d), beat * 0.9) * 0.28, (start * 4 + i) * beat, total)
    write('MUS_Match', out, 0.7)

if __name__ == '__main__':
    sfx()
    music_menu()
    music_match()
    print('->', os.path.abspath(OUT))
