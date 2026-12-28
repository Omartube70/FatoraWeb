/*
 * The shops' websites (Components/Store): language, theme, searching without a full page load, and the basket, which stays in the
 * visitor's browser until they send it to the shop: to its cashier, and on WhatsApp. The page works as plain links and forms without this file.
 */
(function () {
    'use strict';

    var root = document.documentElement;
    var shop = document.querySelector('[data-st-shop]');

    document.addEventListener('click', function (e) {
        var lang = e.target.closest('[data-st-lang]');
        if (lang) {
            document.cookie = 'fx-lang=' + lang.getAttribute('data-st-lang') + '; path=/; max-age=31536000; samesite=lax';
            var url = new URL(location.href);
            url.searchParams.delete('lang');
            // (a refused PIN is the answer to a POST: opened again, not sent again)
            if (url.href === location.href) location.replace(url.href); else location.href = url.href;
            return;
        }
        if (e.target.closest('[data-st-theme]')) {
            var theme = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
            root.setAttribute('data-theme', theme);
            try { localStorage.setItem('fx-theme', theme); } catch (err) { /* private mode */ }
            return;
        }
        if (e.target.closest('[data-st-reload]')) location.reload();
    });

    if (!shop) return;

    // ---- the list: search, categories and pages swap the results in place

    var form = document.querySelector('.st-search');
    var asked = 0;

    function show(href, push) {
        var mine = ++asked;
        var results = document.getElementById('st-results');
        results.setAttribute('aria-busy', 'true');
        return fetch(href, { credentials: 'same-origin' })
            .then(function (response) {
                if (!response.ok) throw new Error(response.status);
                return response.text();
            })
            .then(function (html) {
                if (mine !== asked) return;   // something newer was asked for since
                var next = new DOMParser().parseFromString(html, 'text/html');
                var content = next.getElementById('st-results');
                if (!content) throw new Error('Not the list');
                var chips = results.querySelector('.st-chips');
                var left = chips ? chips.scrollLeft : 0;
                results.replaceWith(content);
                chips = content.querySelector('.st-chips');
                if (chips) chips.scrollLeft = left;
                if (push) history.pushState(null, '', href); else history.replaceState(null, '', href);
                keepCategory();
                paint();
            })
            .catch(function () { if (mine === asked) location.href = href; });
    }

    // the search stays inside the category that is open
    function keepCategory() {
        var category = new URL(location.href).searchParams.get('c');
        var field = form.querySelector('[name=c]');
        if (!category) { if (field) field.remove(); return; }
        if (!field) {
            field = document.createElement('input');
            field.type = 'hidden';
            field.name = 'c';
            form.appendChild(field);
        }
        field.value = category;
    }

    function searchUrl() {
        var params = new URLSearchParams();
        new FormData(form).forEach(function (value, name) { if (String(value).trim()) params.set(name, String(value).trim()); });
        var text = params.toString();
        return location.pathname + (text ? '?' + text : '');
    }

    var typing;
    form.addEventListener('input', function (e) {
        if (e.target.name !== 'q') return;
        clearTimeout(typing);
        typing = setTimeout(function () { show(searchUrl(), false); }, 350);
    });
    form.addEventListener('change', function (e) { if (e.target.name === 'sort') show(searchUrl(), false); });
    form.addEventListener('submit', function (e) {
        e.preventDefault();
        clearTimeout(typing);
        show(searchUrl(), false);
        if (document.activeElement) document.activeElement.blur();
    });

    document.addEventListener('click', function (e) {
        var link = e.target.closest('.st-chips a, .st-pages a');
        if (!link || e.ctrlKey || e.metaKey || e.shiftKey || e.button) return;
        e.preventDefault();
        var page = link.closest('.st-pages');
        show(link.getAttribute('href'), true).then(function () {
            if (page) document.getElementById('st-results').scrollIntoView({ block: 'start' });
        });
    });

    window.addEventListener('popstate', function () { location.reload(); });

    // ---- the basket

    var wordsTag = document.getElementById('st-words');
    if (shop.getAttribute('data-st-orders') !== '1' || !wordsTag) return;

    var words = JSON.parse(wordsTag.textContent);
    var KEY = 'st-basket-' + shop.getAttribute('data-st-shop');
    var WEEK = 7 * 24 * 3600 * 1000;
    var currency = shop.getAttribute('data-st-currency');
    var bar = document.querySelector('[data-st-open]');
    var sheet = document.querySelector('.st-sheet');
    var basket = read(KEY, { at: 0, lines: [] });
    if (!Array.isArray(basket.lines) || Date.now() - basket.at > WEEK) basket.lines = [];   // prices of last week

    function read(key, fallback) {
        try { return JSON.parse(localStorage.getItem(key)) || fallback; } catch (err) { return fallback; }
    }

    function write(key, value) {
        try { localStorage.setItem(key, JSON.stringify(value)); } catch (err) { /* private mode: the basket lives as long as the page */ }
    }

    function money(value) { return value.toLocaleString('en-US', { maximumFractionDigits: 2 }); }

    function lineOf(id, unit) {
        return basket.lines.filter(function (l) { return l.id === id && l.unit === unit; })[0];
    }

    function change(id, unit, step, name, price) {
        var line = lineOf(id, unit);
        if (!line) {
            if (step < 0 || basket.lines.length >= 100) return;
            line = { id: id, unit: unit, name: name, price: price, qty: 0 };
            basket.lines.push(line);
        }
        line.qty = Math.min(9999, line.qty + step);
        if (line.qty <= 0) basket.lines.splice(basket.lines.indexOf(line), 1);
        basket.at = Date.now();
        delete basket.order;   // another order than the one that may have been sent
        write(KEY, basket);
        paint();
    }

    function button(text, label, click) {
        var b = document.createElement('button');
        b.type = 'button';
        b.textContent = text;
        b.setAttribute('aria-label', label);
        b.addEventListener('click', click);
        return b;
    }

    function stepper(box, id, unit, name, price) {
        var line = lineOf(id, unit);
        var focused = box.contains(document.activeElement);
        box.textContent = '';
        if (line) {
            box.append(button('−', words.less + ' ' + name, function () { change(id, unit, -1); }));
            var count = document.createElement('span');
            count.textContent = line.qty;
            box.append(count);
        }
        var more = button('+', words.more + ' ' + name, function () { change(id, unit, 1, name, price); });
        box.append(more);
        box.classList.toggle('is-on', !!line);
        if (focused) more.focus({ preventScroll: true });
    }

    function total() { return basket.lines.reduce(function (sum, l) { return sum + (l.price || 0) * l.qty; }, 0); }

    function paint() {
        var dirty = false;
        document.querySelectorAll('.st-card').forEach(function (card) {
            var id = card.getAttribute('data-id'), name = card.getAttribute('data-name');
            card.querySelectorAll('.st-unit').forEach(function (row) {
                var unit = row.getAttribute('data-unit') || '', price = parseFloat(row.getAttribute('data-price')) || null;
                var line = lineOf(id, unit);
                // the page's price is the newer one
                if (line && line.price !== price) { line.price = price; dirty = true; }
                var box = row.querySelector('[data-st-qty]');
                if (box) stepper(box, id, unit, name, price);
                else if (line) { basket.lines.splice(basket.lines.indexOf(line), 1); dirty = true; }   // not available any more
            });
        });
        if (dirty) write(KEY, basket);

        bar.hidden = basket.lines.length === 0;
        document.body.classList.toggle('st-has-bar', !bar.hidden);
        bar.querySelector('[data-st-count]').textContent = basket.lines.length + ' ' + words.products;
        bar.querySelector('[data-st-total]').textContent = money(total()) + ' ' + currency;
        if (sheet.open) paintSheet();
    }

    function paintSheet() {
        if (!sent.hidden) return;   // it says what became of the order
        if (!basket.lines.length) { sheet.close(); return; }
        var list = sheet.querySelector('[data-st-lines]');
        list.textContent = '';
        basket.lines.forEach(function (l) {
            var item = document.createElement('li'), text = document.createElement('div'), name = document.createElement('b'), info = document.createElement('small');
            name.textContent = l.name + (l.unit ? ' (' + l.unit + ')' : '');
            name.dir = 'auto';
            info.textContent = l.price ? money(l.price) + ' × ' + l.qty + ' = ' + money(l.price * l.qty) + ' ' + currency : words.ask;
            text.append(name, info);
            var qty = document.createElement('span');
            qty.className = 'st-qty';
            stepper(qty, l.id, l.unit, l.name, l.price);
            item.append(text, qty);
            list.append(item);
        });
        sheet.querySelector('[data-st-sum]').textContent = money(total()) + ' ' + currency;
        sheet.querySelector('[data-st-unpriced]').hidden = basket.lines.every(function (l) { return l.price; });
        link();
    }

    var order = sheet.querySelector('[data-st-order]'), sent = sheet.querySelector('[data-st-sent]'), send = sheet.querySelector('[data-st-send]');

    function delivery() { return order.querySelector('[name=st-way]:checked').value === 'delivery'; }

    function paintWay() {
        var box = sheet.querySelector('[data-st-address]');
        box.hidden = !delivery();
        box.querySelector('input').required = delivery();
    }

    function fields() {
        var values = {};
        sheet.querySelectorAll('[data-st-field]').forEach(function (f) { values[f.getAttribute('data-st-field')] = f.value.trim(); });
        return values;
    }

    // The link is ready before it is tapped: a phone opens WhatsApp only straight from a tap.
    function link() {
        var who = fields();
        var text = [words.order + ' ' + shop.getAttribute('data-st-name')];
        if (shop.getAttribute('data-st-wholesale') === '1') text.push('(' + words.wholesale + ')');
        text.push('');
        basket.lines.forEach(function (l, i) {
            text.push((i + 1) + ') ' + l.name + (l.unit ? ' (' + l.unit + ')' : '') + ' × ' + l.qty + ' = '
                + (l.price ? money(l.price * l.qty) : words.ask));
        });
        text.push('', words.total + ': ' + money(total()) + ' ' + currency);
        if (who.name) text.push(words.name + ': ' + who.name);
        if (who.phone) text.push(words.phone + ': ' + who.phone);
        text.push(delivery() ? words.delivery + (who.address ? ': ' + who.address : '') : words.pickup);
        if (who.note) text.push(words.note + ': ' + who.note);
        send.href = 'https://wa.me/' + shop.getAttribute('data-st-whatsapp') + '?text=' + encodeURIComponent(text.join('\n'));
    }

    // the visitor's name and address, for the next order from any shop on this device
    var me = read('st-me', {});
    sheet.querySelectorAll('[data-st-field]').forEach(function (f) {
        var name = f.getAttribute('data-st-field');
        if (name !== 'note' && me[name]) f.value = me[name];
    });
    if (me.pickup) order.querySelector('[value=pickup]').checked = true;
    paintWay();
    sheet.addEventListener('input', function () {
        var who = fields();
        write('st-me', { name: who.name, phone: who.phone, address: who.address, pickup: !delivery() });
        paintWay();
        checkPhone();
        link();
    });

    function checkPhone() {
        var field = sheet.querySelector('[data-st-field=phone]');
        var digits = field.value.replace(/[^0-9\u0660-\u0669]/g, '').length;
        field.setCustomValidity(!field.value.trim() || (digits >= 7 && digits <= 15) ? '' : words.badPhone);
    }

    // ---- sending: the tap opens WhatsApp (a phone does that only straight from a tap) and the same tap hands the order to the shop

    function uuid() {
        if (window.crypto && crypto.randomUUID) return crypto.randomUUID();
        var b = crypto.getRandomValues(new Uint8Array(16));
        b[6] = b[6] & 15 | 64; b[8] = b[8] & 63 | 128;
        return Array.prototype.map.call(b, function (x, i) { return (i === 4 || i === 6 || i === 8 || i === 10 ? '-' : '') + (x + 256).toString(16).slice(1); }).join('');
    }

    function tell(title, text) {
        order.hidden = true;
        sent.hidden = false;
        sent.querySelector('[data-st-sent-title]').textContent = title;
        sent.querySelector('[data-st-sent-text]').textContent = text;
        if (!sheet.open) sheet.showModal();
        sent.focus();
    }

    // (when it opens, not when it closes: a browser may tell of the closing after it is open again)
    function fresh() { order.hidden = false; sent.hidden = true; }

    var sending = false;
    send.addEventListener('click', function (e) {
        checkPhone();
        if (sending || !order.reportValidity()) { e.preventDefault(); return; }
        sending = true;
        var who = fields();
        // the same basket sent again (the answer was lost, say) is the same order there
        if (!basket.order) { basket.order = uuid(); write(KEY, basket); }
        var mine = basket.order;
        sent.querySelector('[data-st-again]').href = send.href;
        sent.querySelector('[data-st-again]').hidden = true;
        sent.querySelector('[data-st-done]').hidden = true;

        fetch(location.pathname.replace(/\/+$/, '') + '/order', {
            method: 'POST', credentials: 'same-origin', keepalive: true, headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                id: mine, name: who.name, phone: who.phone, delivery: delivery(), address: delivery() ? who.address : null, note: who.note,
                lines: basket.lines.map(function (l) { return { id: l.id, unit: l.unit, qty: l.qty, price: l.price }; })
            })
        }).then(function (r) { return r.json().then(function (answer) { return r.ok ? answer : Promise.reject(answer.errorCode); }); }).then(function (receipt) {
            tell(words.sent, words.sentText.replace('{0}', receipt.number).replace('{1}', money(receipt.total) + ' ' + currency));
            if (basket.order === mine) {
                basket.lines = [];
                delete basket.order;
                write(KEY, basket);
            }
        }).catch(function (code) {
            if (code === 'products_changed') {
                tell(words.changed, words.changedText);
                show(location.pathname + location.search, false);
            }
            else if (code === 'bad_phone') tell(words.badPhone, words.notSentText);
            else tell(words.notSent, words.notSentText);
        }).then(function () {
            sending = false;
            sent.querySelector('[data-st-again]').hidden = false;
            sent.querySelector('[data-st-done]').hidden = false;
            paint();
        });
        // (after the link has done its work: a hidden link opens nothing)
        setTimeout(function () { if (sending) tell(words.sending, ''); }, 0);
    });
    sent.querySelector('[data-st-done]').addEventListener('click', function () { sheet.close(); });

    bar.addEventListener('click', function () { fresh(); sheet.showModal(); paintSheet(); });
    sheet.addEventListener('click', function (e) { if (e.target === sheet) sheet.close(); });
    // Enter in a field is not "close"
    sheet.addEventListener('keydown', function (e) { if (e.key === 'Enter' && e.target.tagName === 'INPUT') e.preventDefault(); });
    sheet.querySelector('[data-st-clear]').addEventListener('click', function () {
        basket.lines = [];
        delete basket.order;
        write(KEY, basket);
        paint();
    });

    paint();
})();
