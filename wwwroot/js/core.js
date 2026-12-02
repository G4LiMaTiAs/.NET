// Wspólne funkcje minigier
if (!sessionStorage.playerId) sessionStorage.playerId = crypto.randomUUID();

// Usuwanie wyników zapisanych dla poprzednich baz (po resecie bazy)
try {
    const stamp = (document.querySelector('meta[name=player]')?.content || '').split('-')[0];
    Object.keys(localStorage)
        .filter(k => k.startsWith('filmdle:') && !k.startsWith(`filmdle:${stamp}-`))
        .forEach(k => localStorage.removeItem(k));
} catch { }

const Core = {
    // { gameType, day, dateKey, maxAttempts } z nagłówka gry
    ctx() {
        const d = document.getElementById('gameRoot').dataset;
        return { ...d, maxAttempts: +d.maxAttempts };
    },

    // GET gdy brak body, POST (z tokenem antyforgery) gdy jest body
    async api(url, body) {
        const res = await fetch(url, body === undefined ? {} : {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('meta[name=csrf]').content
            },
            body: JSON.stringify(body)
        });
        if (!res.ok) throw new Error('Błąd serwera (' + res.status + ')');
        return res.json();
    },

    // Stan gry w localStorage (próby + wynik), osobno dla każdej daty i gry
    get(dateKey, game) {
        try { return JSON.parse(localStorage.getItem(Core.key(dateKey, game))); } catch { return null; }
    },
    load(ctx) { return Core.get(ctx.dateKey, ctx.gameType); },
    save(ctx, state) { localStorage.setItem(Core.key(ctx.dateKey, ctx.gameType), JSON.stringify(state)); },

    // Klucz zależy od konta (lub gościa) i bazy, więc inne konto albo reset bazy zaczyna od zera
    key(dateKey, game) {
        const player = document.querySelector('meta[name=player]')?.content || 'guest';
        return `filmdle:${player}:${dateKey}:${game}`;
    },

    // Wywołać raz na koniec gry: zapis lokalny + na serwer (dla zalogowanych)
    async finish(ctx, state, won, attempts) {
        let score = 0;
        try { score = (await Core.api('/api/results', { gameType: ctx.gameType, day: ctx.day, won, attempts })).score; } catch { }
        Object.assign(state, { finished: true, won, attempts, score });
        Core.save(ctx, state);
    },

    // Panel wyniku w <div id="result">
    showResult(ctx, state, answer, extraHtml = '') {
        const el = document.getElementById('result');
        el.innerHTML = `
            <div class="sdv-wood-inset p-4 text-center game-result ${state.won ? 'win' : 'lose'}">
                <div class="pixel-font fs-2 ${state.won ? 'text-warning' : 'text-danger'}">${state.won ? '🏆 BRAWO!' : '💀 KONIEC PRÓB'}</div>
                ${answer ? `<p>Odpowiedź: <strong class="text-warning">${Core.esc(answer)}</strong></p>` : ''}
                <p>Próby: ${state.attempts} / ${ctx.maxAttempts} • Punkty: <strong>${state.score}</strong></p>
                ${extraHtml}
                <a href="/" class="sdv-btn sdv-btn-wood sdv-btn-sm">🏠 Wróć do tablicy</a>
            </div>`;
        el.classList.remove('d-none');
    },

    attempts(used, max) { document.getElementById('attempts').textContent = `${used} / ${max}`; },

    esc(text) {
        const div = document.createElement('div');
        div.textContent = text ?? '';
        return div.innerHTML;
    }
};
