/*
 * The shop owner's pages: the sign-in by an e-mail code and the control panel of the shop's website. Everything goes through
 * /my-store/api, which adds the owner's token on the server. What comes from the shop (names, categories) is written with
 * textContent only.
 */
(function () {
    'use strict';

    var words = JSON.parse(document.getElementById('sp-words').textContent);
    var HEADERS = { 'Content-Type': 'application/json', 'X-My-Store': '1' };

    function $(selector, from) { return (from || document).querySelector(selector); }
    function all(selector, from) { return Array.prototype.slice.call((from || document).querySelectorAll(selector)); }
    function on(target, type, run) { target.addEventListener(type, run); }
    function say(key) {
        var text = words[key] || words.failed;
        for (var i = 1; i < arguments.length; i++) text = text.replace('{' + (i - 1) + '}', arguments[i]);
        return text;
    }
    function make(tag, text, className) {
        var e = document.createElement(tag);
        if (text != null) e.textContent = text;
        if (className) e.className = className;
        return e;
    }
    function Refused(code, status) { this.code = code; this.status = status; }

    // ================================================================ sign-in

    var login = $('[data-sp-login]');
    if (login) {
        var emailForm = $('[data-sp-email]'), codeForm = $('[data-sp-code]'), problem = $('[data-sp-error]'), email = '';

        var ask = function (path, body) {
            return fetch(login.getAttribute('data-api') + '/api/client-otp/' + path, {
                method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body)
            }).then(function (r) {
                return r.json().catch(function () { return {}; }).then(function (answer) {
                    if (!r.ok) throw new Refused(answer.errorCode || (r.status === 429 ? 'otp_throttled' : 'failed'), r.status);
                    return answer.data;
                });
            });
        };
        var submit = function (form, run) {
            on(form, 'submit', function (e) {
                e.preventDefault();
                var button = $('.st-btn', form);
                button.disabled = true;
                problem.hidden = true;
                run().catch(function (error) {
                    problem.textContent = say(error.code || 'failed');
                    problem.hidden = false;
                }).then(function () { button.disabled = false; });
            });
        };

        submit(emailForm, function () {
            email = emailForm.email.value.trim();
            return ask('request', { email: email, purpose: 'signin' }).then(function () {
                emailForm.hidden = true;
                codeForm.hidden = false;
                codeForm.code.focus();
            });
        });
        submit(codeForm, function () {
            // Arabic digits become 0-9
            var code = codeForm.code.value.replace(/[٠-٩]/g, function (d) { return d.charCodeAt(0) - 0x660; }).replace(/\D/g, '');
            return ask('verify', { email: email, purpose: 'signin', code: code })
                .then(function (data) { return fetch('/my-store/session', { method: 'POST', headers: HEADERS, body: JSON.stringify({ proof: data.proof }) }); })
                .then(function (r) {
                    if (r.ok) { location.href = '/my-store'; return; }
                    return r.json().catch(function () { return {}; }).then(function (a) { throw new Refused(a.errorCode, r.status); });
                });
        });
        on($('[data-sp-back]'), 'click', function () {
            codeForm.hidden = true;
            codeForm.reset();
            emailForm.hidden = false;
            problem.hidden = true;
            emailForm.email.focus();
        });
        return;
    }

    // ================================================================ the panel

    var root = $('[data-sp-panel]');
    if (!root) return;

    var panel = null;                                                      // the server's StorePanel
    var query = { view: 'site', search: '', category: '', page: 1 };
    var list = { items: [], total: 0, page: 1, pageSize: 50 };
    var picked = {};
    var settings = $('[data-sp-settings]');
    var settingsDirty = false;

    function call(method, path, body) {
        return fetch('/my-store/api' + path, { method: method, headers: HEADERS, body: body === undefined ? undefined : JSON.stringify(body) })
            .then(function (r) {
                if (r.status === 401) { settingsDirty = false; location.href = '/my-store/login'; return new Promise(function () { }); }
                return r.json().catch(function () { return {}; }).then(function (answer) {
                    if (r.status === 403 && /^site_/.test(answer.errorCode || '')) { notAccepted(answer.errorCode); return new Promise(function () { }); }
                    if (!r.ok) throw new Refused(answer.errorCode || 'failed', r.status);
                    return answer.data;
                });
            });
    }

    // ---------------------------------------------------------------- a website that is not accepted (yet, or any more): only this card

    function notAccepted(code) {
        settingsDirty = false;
        all('dialog[open]').forEach(function (d) { d.close(); });
        $('[data-sp-loading]').hidden = true;
        $('[data-sp-body]').hidden = true;
        $('[data-sp-approval-title]').textContent = say(code);
        $('[data-sp-approval-text]').textContent = say(code + '_text');
        $('[data-sp-ask]').hidden = code !== 'site_not_asked' && code !== 'site_refused';
        $('[data-sp-approval]').hidden = false;
        root.removeAttribute('aria-busy');
    }
    on($('[data-sp-ask]'), 'click', function (e) {
        // (the page's first question again: the server says what the request became)
        busy(e.currentTarget, function () { return call('POST', '/request', {}).then(function () { location.reload(); }); });
    });

    var toastTimer;
    function toast(text, bad) {
        var box = $('[data-sp-toast]');
        // over an open dialog the page's own layer is not seen
        (document.querySelector('dialog[open]') || document.body).appendChild(box);
        box.textContent = text;
        box.classList.toggle('is-bad', !!bad);
        box.hidden = false;
        clearTimeout(toastTimer);
        toastTimer = setTimeout(function () { box.hidden = true; }, bad ? 6000 : 3000);
    }
    function complain(error) { toast(say(error.code || 'failed'), true); }

    /** Runs something from a button once at a time. */
    function busy(button, run) {
        if (button.disabled) return;
        button.disabled = true;
        return Promise.resolve().then(run).catch(complain).then(function () { button.disabled = false; });
    }

    function money(value) { return value == null ? null : Number(value).toLocaleString('en-US', { maximumFractionDigits: 2 }); }
    function pictureUrl(name) { return root.getAttribute('data-api') + '/api/store/image/' + panel.shopId + '/' + name; }

    /** A typed number: Arabic digits and separators are read too. undefined = not a number, null = empty. */
    function number(text) {
        text = String(text).trim().replace(/[٠-٩]/g, function (d) { return d.charCodeAt(0) - 0x660; }).replace(/٫/g, '.').replace(/[,٬\s]/g, '').replace(/[−–]/g, '-');
        if (!text) return null;
        return /^[+-]?\d*\.?\d+$|^[+-]?\d+\.$/.test(text) ? parseFloat(text) : undefined;
    }

    // ---------------------------------------------------------------- the top: open / closed, links, first steps

    function linkOf(kind) {
        var retail = location.origin + '/' + panel.settings.slug;
        return kind === 'retail' ? retail : retail + '/w/' + panel.wholesaleKey;
    }

    function options(select, first, items, chosen) {
        select.textContent = '';
        select.append(new Option(first, ''));
        items.forEach(function (i) { select.append(new Option(i.text, i.value)); });
        select.value = chosen || '';
        if (select.selectedIndex < 0) select.value = '';
    }

    function categoryItems() { return panel.categories.map(function (c) { return { text: c.name, value: c.id }; }); }

    function show(next, keepSettings) {
        panel = next;
        var s = panel.settings, counts = panel.counts;

        $('[data-sp-shop]').textContent = s.name;
        $('[data-sp-state]').textContent = say(panel.paused ? 'paused' : s.isEnabled ? 'open' : 'closed');
        $('.sp-status').classList.toggle('is-open', s.isEnabled && !panel.paused);
        $('[data-sp-toggle]').textContent = say(s.isEnabled ? 'closeIt' : 'openIt');
        ['retail', 'wholesale'].forEach(function (kind) {
            $('[data-sp-' + kind + ']').textContent = linkOf(kind).replace(/^https?:\/\//, '');
            $('[data-sp-visit=' + kind + ']').href = linkOf(kind);
        });
        $('[data-sp-wholesale-row]').hidden = !s.wholesaleEnabled;
        $('[data-sp-pin]').textContent = s.wholesalePin || '';
        $('[data-sp-last]').textContent = panel.refreshedAt && counts.cashier ? say('lastData', new Date(panel.refreshedAt).toLocaleString(document.documentElement.lang === 'ar' ? 'ar-EG' : 'en-GB')) : '';

        $('[data-sp-start]').hidden = panel.imported || !counts.notAdded;
        $('[data-sp-import]').textContent = say('importAll', counts.notAdded);
        $('[data-sp-no-sync]').hidden = counts.cashier > 0;

        var numbers = { site: counts.onSite, 'new': counts.notAdded, removed: counts.removed, out: counts.unavailable, stopped: counts.stopped };
        all('[data-view]').forEach(function (b) {
            var view = b.getAttribute('data-view'), n = $('b', b);
            if (n) n.textContent = numbers[view];
            // an empty list that only matters when there is something in it
            b.hidden = view === 'stopped' && !counts.stopped && query.view !== 'stopped';
        });
        options($('[data-sp-category]'), words.all, categoryItems(), query.category);
        if (!keepSettings) fillSettings();
        fillCategories();
    }

    function reload(keepSettings) { return call('GET', '').then(function (p) { show(p, keepSettings); }); }

    /** The settings as they are saved, with something changed (what is typed in the form and not saved yet stays there). */
    function saveSettings(changes) {
        return call('PUT', '/settings', Object.assign({}, panel.settings, changes));
    }

    on($('[data-sp-toggle]'), 'click', function (e) {
        busy(e.currentTarget, function () {
            return saveSettings({ isEnabled: !panel.settings.isEnabled }).then(function (p) { show(p, settingsDirty); }).catch(function (error) {
                complain(error);
                if (error.code === 'whatsapp_required') { tab('settings'); settings.elements.whatsApp.focus(); }
            });
        });
    });

    all('[data-sp-copy]').forEach(function (b) {
        on(b, 'click', function () {
            navigator.clipboard.writeText(linkOf(b.getAttribute('data-sp-copy'))).then(function () { toast(say('copied')); }, function () { complain({}); });
        });
    });

    on($('[data-sp-new-link]'), 'click', function (e) {
        if (!confirm(say('askLink'))) return;
        busy(e.currentTarget, function () { return call('POST', '/wholesale-link', {}).then(function (p) { show(p, settingsDirty); toast(say('saved')); }); });
    });

    on($('[data-sp-import]'), 'click', function (e) {
        busy(e.currentTarget, function () { return call('POST', '/products/status', { action: 'add' }).then(function (n) { return after(n); }); });
    });

    on($('[data-sp-sign-out]'), 'click', function (e) {
        busy(e.currentTarget, function () {
            return fetch('/my-store/sign-out', { method: 'POST', headers: HEADERS }).then(function () { location.href = '/my-store/login'; });
        });
    });
    on($('[data-sp-everywhere]'), 'click', function (e) {
        if (!confirm(say('askSignOut'))) return;
        busy(e.currentTarget, function () { return call('POST', '/sign-out-everywhere', {}).then(function () { location.href = '/my-store/login'; }); });
    });

    function tab(name) {
        all('[data-sp-tab]').forEach(function (b) { b.toggleAttribute('aria-current', b.getAttribute('data-sp-tab') === name); });
        all('[data-sp-section]').forEach(function (s) { s.hidden = s.getAttribute('data-sp-section') !== name; });
    }
    all('[data-sp-tab]').forEach(function (b) { on(b, 'click', function () { tab(b.getAttribute('data-sp-tab')); }); });

    // ---------------------------------------------------------------- the orders

    var orders = { view: 'open', page: 1 }, ordersKnown = null, ordersAsked = 0;

    function loadOrders(quiet) {
        var mine = ++ordersAsked;
        return call('GET', '/orders?view=' + orders.view + '&page=' + orders.page).then(function (answer) {
            if (mine !== ordersAsked) return;
            if (!answer.items.length && orders.page > 1) { orders.page--; return loadOrders(quiet); }
            paintOrders(answer);
        }).catch(function (error) { if (!quiet) complain(error); });
    }

    function paintOrders(answer) {
        var mark = $('[data-sp-new-orders]');
        mark.textContent = answer.new;
        mark.hidden = !answer.new;
        if (ordersKnown !== null && answer.new > ordersKnown) toast(say('newOrder'));
        ordersKnown = answer.new;

        all('[data-orders]').forEach(function (b) { b.toggleAttribute('aria-current', b.getAttribute('data-orders') === orders.view); });
        if (orders.view === 'open') $('[data-orders=open] b').textContent = answer.total;

        var box = $('[data-sp-orders]');
        box.textContent = '';
        if (!answer.items.length) box.append(make('li', say(orders.view === 'open' ? 'noOrders' : 'noDone'), 'st-empty'));
        answer.items.forEach(function (o) { box.append(orderCard(o)); });

        var pages = Math.max(1, Math.ceil(answer.total / answer.pageSize)), nav = $('[data-sp-order-pages]');
        nav.hidden = pages < 2;
        $('span', nav).textContent = answer.page + ' / ' + pages;
        $('[data-page="-1"]', nav).disabled = answer.page <= 1;
        $('[data-page="1"]', nav).disabled = answer.page >= pages;
    }

    function orderCard(o) {
        var li = make('li', null, 'sp-order'), head = make('div', null, 'sp-order__head'), badges = make('div', null, 'sp-badges');
        var when = new Date(o.createdAt).toLocaleString(document.documentElement.lang === 'ar' ? 'ar-EG' : 'en-GB', { dateStyle: 'medium', timeStyle: 'short' });
        badges.append(o.status === 0 ? badge(say('orderNew')) : o.status === 1 ? badge(say('orderTaken', o.takenBy || '')) :
            o.status === 3 ? badge(say('orderRefused'), true) : badge(o.invoiceNumber ? say('orderSold', o.invoiceNumber) : say('orderDone')));
        if (o.isWholesale) badges.append(badge(words.wholesale));
        badges.append(badge(say(o.isDelivery ? 'orderDelivery' : 'orderPickup')));
        head.append(make('b', say('order', o.number)), make('small', when), badges);

        var who = make('div', null, 'sp-order__who'), name = make('b', o.customerName), phone = make('a', o.phone, 'st-link');
        name.dir = 'auto';
        phone.href = 'tel:' + o.phone;
        phone.dir = 'ltr';
        who.append(name, phone);
        if (o.whatsApp) {
            var chat = make('a', say('orderWhatsApp'), 'st-link st-link--wa');
            chat.href = 'https://wa.me/' + o.whatsApp;
            chat.target = '_blank';
            chat.rel = 'noopener';
            who.append(chat);
        }
        [o.address, o.note, o.reason].forEach(function (text) {
            if (!text) return;
            var p = make('p', text);
            p.dir = 'auto';
            who.append(p);
        });

        var lines = make('ul', null, 'sp-order__lines');
        o.lines.forEach(function (l) {
            var line = make('li'), what = make('span', l.name + (l.unit ? ' (' + l.unit + ')' : '') + ' × ' + money(l.quantity)), price = make('span');
            what.dir = 'auto';
            price.append(make('b', l.price == null ? say('orderAsk') : money(l.price * l.quantity)));
            if (l.seenPrice != null && l.price != null && l.seenPrice !== l.price) price.append(' ', make('small', say('orderSeen', money(l.seenPrice))));
            line.append(what, price);
            lines.append(line);
        });
        var sum = make('li');
        sum.append(make('b', say('orderTotal')), make('b', money(o.total) + ' ' + (panel.settings.currency || '')));
        lines.append(sum);

        var actions = make('div', null, 'sp-order__do');
        function action(key, name, className, ask) {
            var b = make('button', say(key), 'st-tool' + (className || ''));
            b.type = 'button';
            on(b, 'click', function () {
                var reason = ask ? ask() : '';
                if (reason === null || reason === false) return;
                busy(b, function () {
                    return call('POST', '/orders/' + o.id, { action: name, reason: reason === true ? null : reason || null })
                        .then(function () { ordersKnown = null; return loadOrders(); }, function (error) { complain(error); return loadOrders(true); });
                });
            });
            actions.append(b);
        }
        if (o.status < 2) {
            action('orderFinish', 'done', '', function () { return confirm(say('askFinish', o.number)); });
            action('orderRefuse', 'refuse', ' sp-bad', function () { return prompt(say('askRefuse'), ''); });
        }
        else if (!o.invoiceNumber) action('orderReopen', 'reopen');

        li.append(head, who, lines, actions);
        return li;
    }

    all('[data-orders]').forEach(function (b) {
        on(b, 'click', function () { orders = { view: b.getAttribute('data-orders'), page: 1 }; loadOrders(); });
    });
    all('[data-sp-order-pages] [data-page]').forEach(function (b) {
        on(b, 'click', function () { orders.page += Number(b.getAttribute('data-page')); loadOrders(); });
    });
    // while somebody looks at the page (not while they read a finished page, or type)
    setInterval(function () { if (panel && !document.hidden && orders.view === 'open') loadOrders(true); }, 30000);
    on(document, 'visibilitychange', function () { if (panel && !document.hidden && orders.view === 'open') loadOrders(true); });

    // ---------------------------------------------------------------- the products

    var asked = 0;
    function load() {
        var mine = ++asked;
        var q = '?view=' + query.view + '&page=' + query.page + (query.search ? '&search=' + encodeURIComponent(query.search) : '') + (query.category ? '&category=' + query.category : '');
        return call('GET', '/products' + q).then(function (answer) {
            if (mine !== asked) return;
            // the last page emptied: the one before it
            if (!answer.items.length && query.page > 1) { query.page--; return load(); }
            list = answer;
            picked = {};
            paint();
        }).catch(complain);
    }

    /** After a change to many products. */
    function after(changed) {
        toast(say('changed', changed));
        return reload(settingsDirty).then(load);
    }

    function badge(text, bad) { return make('i', text, bad ? 'is-bad' : ''); }

    function row(p) {
        var li = make('li', null, 'sp-row');

        var check = make('input');
        check.type = 'checkbox';
        check.setAttribute('aria-label', p.name);
        check.setAttribute('data-id', p.id);
        on(check, 'change', function () {
            if (check.checked) picked[p.id] = true; else delete picked[p.id];
            paintBulk();
        });

        var picture = make(p.image ? 'img' : 'span', p.image ? null : (p.name.trim()[0] || '•'), 'sp-row__pic');
        if (p.image) { picture.src = pictureUrl(p.image); picture.alt = ''; picture.loading = 'lazy'; }

        var text = make('div', null, 'sp-row__text');
        var name = make('b', p.name);
        name.dir = 'auto';
        var category = panel.categories.filter(function (c) { return c.id === p.categoryId; })[0];
        var info = [category ? category.name : words.noCategory];
        if (p.barcode) info.push(p.barcode);
        if (p.fromCashier && p.stock != null) info.push(words.stock + ': ' + money(p.stock));
        var badges = make('div', null, 'sp-badges');
        if (!p.fromCashier) badges.append(badge(words.own));
        if (p.fromCashier && p.units.some(function (u) { return u.retailCustom || u.wholesaleCustom; })) badges.append(badge(words.special));
        if (p.stopped) badges.append(badge(words.stopped, true));
        else if (p.status === 1 && !p.available) badges.append(badge(words.out, true));
        text.append(name, make('small', info.join(' · ')), badges);

        var prices = make('div', null, 'sp-row__prices');
        p.units.forEach(function (u) {
            var line = make('span');
            if (p.units.length > 1 && u.name) line.append(make('bdi', u.name), ': ');
            line.append(make('small', words.retail + ' '), make('b', money(u.retail) || words.noPrice),
                make('small', ' · ' + words.wholesale + ' '), make('span', money(u.wholesale) || words.noPrice));
            prices.append(line);
        });

        var actions = make('div', null, 'sp-row__do');
        var status = p.status === 1 ? 'remove' : p.status === 2 ? 'restore' : 'add';
        if (p.status === 1) {
            var edit = make('button', say('editProduct'), 'st-tool');
            edit.type = 'button';
            on(edit, 'click', function () { openProduct(p); });
            actions.append(edit);
        }
        var move = make('button', say(status), 'st-tool' + (status === 'remove' ? ' sp-bad' : ''));
        move.type = 'button';
        on(move, 'click', function () {
            if (status === 'remove' && !confirm(say('askRemove', '«' + p.name + '»'))) return;
            busy(move, function () { return call('POST', '/products/status', { action: status, ids: [p.id] }).then(after); });
        });
        actions.append(move);

        li.append(check, picture, text, prices, actions);
        return li;
    }

    function paint() {
        all('[data-view]').forEach(function (b) { b.toggleAttribute('aria-current', b.getAttribute('data-view') === query.view); });
        var box = $('[data-sp-list]');
        box.textContent = '';
        if (list.items.length) list.items.forEach(function (p) { box.append(row(p)); });
        else box.append(make('li', say(query.view === 'site' && !query.search && !query.category ? 'emptySite' : 'empty'), 'st-empty'));

        var pages = Math.max(1, Math.ceil(list.total / list.pageSize)), nav = $('[data-sp-pages]');
        nav.hidden = pages < 2;
        $('span', nav).textContent = say('page', list.page, pages);
        $('[data-page="-1"]', nav).disabled = list.page <= 1;
        $('[data-page="1"]', nav).disabled = list.page >= pages;
        paintBulk();
    }

    function paintBulk() {
        var ids = Object.keys(picked), view = query.view;
        var allBox = $('[data-sp-all]');
        allBox.checked = ids.length > 0 && ids.length === list.items.length;
        allBox.indeterminate = ids.length > 0 && ids.length < list.items.length;
        $('[data-sp-selected]').textContent = ids.length ? say('selected', ids.length) : money(list.total) + ' ' + words.products;
        $('[data-sp-bulk]').hidden = !ids.length;
        all('[data-bulk]').forEach(function (b) {
            var action = b.getAttribute('data-bulk');
            b.hidden = view === 'new' ? action !== 'add' : view === 'removed' ? action !== 'restore' : action === 'add' || action === 'restore';
        });

        // everything in the list at once (a search is not a list the server can take whole)
        var every = $('[data-sp-every]');
        every.hidden = ids.length > 0 || !!query.search || !list.total || ['site', 'new', 'removed'].indexOf(view) < 0;
        every.textContent = say(view === 'site' ? 'remove' : view === 'new' ? 'add' : 'restore') + ': ' + words.all.split(' ')[0] + ' (' + money(list.total) + ')';
        every.classList.toggle('sp-bad', view === 'site');
    }

    on($('[data-sp-every]'), 'click', function (e) {
        var action = query.view === 'site' ? 'remove' : query.view === 'new' ? 'add' : 'restore';
        if (action === 'remove' && !confirm(say('askRemoveAll', list.total))) return;
        busy(e.currentTarget, function () { return call('POST', '/products/status', { action: action, categoryId: query.category || null }).then(after); });
    });

    on($('[data-sp-all]'), 'change', function (e) {
        picked = {};
        all('[data-sp-list] [data-id]').forEach(function (c) {
            c.checked = e.target.checked;
            if (c.checked) picked[c.getAttribute('data-id')] = true;
        });
        paintBulk();
    });

    all('[data-bulk]').forEach(function (b) {
        on(b, 'click', function () {
            var ids = Object.keys(picked), action = b.getAttribute('data-bulk');
            if (action === 'remove' && !confirm(say('askRemove', ids.length))) return;
            busy(b, function () {
                return (action === 'out' || action === 'in'
                    ? call('POST', '/products/availability', { ids: ids, availability: action === 'out' ? 2 : 0 })
                    : call('POST', '/products/status', { action: action, ids: ids })).then(after);
            });
        });
    });

    all('[data-view]').forEach(function (b) {
        on(b, 'click', function () { query.view = b.getAttribute('data-view'); query.page = 1; load(); });
    });
    var typing;
    on($('[data-sp-search]'), 'input', function (e) {
        clearTimeout(typing);
        typing = setTimeout(function () { query.search = e.target.value.trim(); query.page = 1; load(); }, 350);
    });
    on($('[data-sp-category]'), 'change', function (e) { query.category = e.target.value; query.page = 1; load(); });
    all('[data-sp-pages] [data-page]').forEach(function (b) {
        on(b, 'click', function () {
            query.page = list.page + Number(b.getAttribute('data-page'));
            load().then(function () { $('[data-sp-views]').scrollIntoView({ block: 'start' }); });
        });
    });

    // ---------------------------------------------------------------- pictures: made small here, so a phone's photo goes up quickly

    function shrink(file, side) {
        return new Promise(function (resolve, reject) {
            var url = URL.createObjectURL(file), image = new Image();
            image.onload = function () {
                var scale = Math.min(1, side / Math.max(image.naturalWidth, image.naturalHeight));
                var canvas = document.createElement('canvas');
                canvas.width = Math.max(1, Math.round(image.naturalWidth * scale));
                canvas.height = Math.max(1, Math.round(image.naturalHeight * scale));
                var paper = canvas.getContext('2d');
                paper.fillStyle = '#fff';
                paper.fillRect(0, 0, canvas.width, canvas.height);
                paper.drawImage(image, 0, 0, canvas.width, canvas.height);
                URL.revokeObjectURL(url);
                var quality = 0.86, data;
                do { data = canvas.toDataURL('image/jpeg', quality); quality -= 0.12; } while (data.length > 500000 && quality > 0.3);
                resolve(data);
            };
            image.onerror = function () { URL.revokeObjectURL(url); reject(new Refused('bad_picture')); };
            image.src = url;
        });
    }
    function bytesOf(dataUrl) { return dataUrl.slice(dataUrl.indexOf(',') + 1); }

    // ---------------------------------------------------------------- one product

    var dialog = $('[data-sp-product]'), form = $('form', dialog), editing = null, picture;   // picture: undefined = as it is

    all('[data-sp-close]').forEach(function (b) { on(b, 'click', function () { b.closest('dialog').close(); }); });

    function showPicture(src) {
        var img = $('[data-sp-picture]');
        img.hidden = !src;
        if (src) img.src = src; else img.removeAttribute('src');
    }

    function openProduct(p) {
        editing = p;
        picture = undefined;
        form.reset();
        $('[data-sp-problem]', form).hidden = true;
        $('#sp-product-title').textContent = say(p ? 'editProduct' : 'newProduct');
        showPicture(p && p.image ? pictureUrl(p.image) : null);
        $('[data-sp-picture-cashier]').hidden = !(p && p.fromCashier && p.hasOwnImage);
        form.elements.name.value = p ? p.name : '';
        form.details.value = p && p.details || '';
        form.availability.value = p ? p.availability : 0;
        options(form.category, words.noCategory, categoryItems(), p ? p.categoryId : query.category);
        $('[data-sp-cashier-name]').textContent = p && p.fromCashier && p.cashierName !== p.name ? words.cashierPrice + ': ' + p.cashierName : '';
        $('[data-sp-add-unit]').hidden = !!(p && p.fromCashier);
        $('[data-sp-units]').textContent = '';
        (p ? p.units : [{ name: '', factor: 1 }]).forEach(addUnit);
        dialog.showModal();
        dialog.scrollTop = 0;
    }

    function addUnit(u) {
        var cashier = !!(editing && editing.fromCashier);
        var part = $('#sp-unit').content.cloneNode(true).firstElementChild;
        $('legend', part).textContent = cashier ? u.name : '';
        $('[data-own]', part).hidden = cashier;
        $('[data-unit-off]', part).hidden = cashier;
        $('[data-u=name]', part).value = u.name || '';
        $('[data-u=factor]', part).value = u.factor || 1;
        ['retail', 'wholesale'].forEach(function (kind) {
            var input = $('[data-u=' + kind + ']', part), reset = $('[data-reset=' + kind + ']', part);
            var theirs = kind === 'retail' ? u.cashierRetail : u.cashierWholesale;
            input.value = u[kind] != null ? u[kind] : u[kind + 'Custom'] ? 0 : '';
            input.custom = !cashier || !!u[kind + 'Custom'];
            reset.hidden = !cashier || !input.custom;
            if (theirs != null) reset.append(' (' + money(theirs) + ')');
            on(input, 'input', function () { input.custom = true; reset.hidden = !cashier; });
            on(reset, 'click', function (e) {
                e.preventDefault();
                input.custom = false;
                input.value = theirs != null ? theirs : '';
                reset.hidden = true;
            });
        });
        on($('[data-unit-off]', part), 'click', function () { if ($('[data-sp-units]').children.length > 1) part.remove(); });
        $('[data-sp-units]').append(part);
    }

    on($('[data-sp-new]'), 'click', function () { openProduct(null); });
    on($('[data-sp-add-unit]'), 'click', function () { addUnit({ name: '', factor: '' }); });

    on($('[data-sp-picture-file]'), 'change', function (e) {
        var file = e.target.files[0];
        e.target.value = '';
        if (file) shrink(file, 900).then(function (data) { picture = bytesOf(data); showPicture(data); }).catch(complain);
    });
    on($('[data-sp-picture-off]'), 'click', function () { picture = ''; showPicture(null); });
    on($('[data-sp-picture-cashier]'), 'click', function () { picture = null; showPicture(null); $('[data-sp-picture-cashier]').hidden = true; });

    function readUnits() {
        var cashier = !!(editing && editing.fromCashier);
        return all('.sp-unit', form).map(function (part, i) {
            var unit = { name: cashier ? editing.units[i].name : $('[data-u=name]', part).value.trim(), factor: cashier ? editing.units[i].factor : number($('[data-u=factor]', part).value) || 1 };
            ['retail', 'wholesale'].forEach(function (kind) {
                var input = $('[data-u=' + kind + ']', part), value = number(input.value);
                if (value === undefined || value < 0) { input.focus(); throw new Refused('bad_price'); }
                unit[kind] = value;
                // an emptied price is the cashier's again
                unit[kind + 'Custom'] = !cashier || (input.custom && value !== null);
            });
            return unit;
        });
    }

    on(form, 'submit', function (e) {
        e.preventDefault();
        var button = $('.st-btn', form), problem = $('[data-sp-problem]', form);
        if (button.disabled) return;
        button.disabled = true;
        problem.hidden = true;
        Promise.resolve().then(function () {
            var body = {
                name: form.elements.name.value, details: form.details.value, categoryId: form.category.value || null,
                availability: Number(form.availability.value), units: readUnits()
            };
            return editing ? call('PUT', '/products/' + editing.id, body) : call('POST', '/products', body);
        }).then(function (saved) {
            // from here on it exists: a picture that fails and a second press do not make it twice
            editing = saved;
            return picture === undefined ? saved : call('PUT', '/products/' + saved.id + '/picture', { data: picture });
        }).then(function () {
            dialog.close();
            toast(say('saved'));
            return reload(settingsDirty).then(load);
        }).catch(function (error) {
            problem.textContent = say(error.code || 'failed');
            problem.hidden = false;
        }).then(function () { button.disabled = false; });
    });

    // ---------------------------------------------------------------- prices by a percentage

    var percent = $('[data-sp-percent]'), percentForm = $('form', percent);
    on($('[data-sp-prices]'), 'click', function () {
        percentForm.reset();
        $('[data-sp-problem]', percentForm).hidden = true;
        options(percentForm.category, words.all, categoryItems(), query.category);
        percent.showModal();
    });
    function changePrices(button, body, question) {
        if (!confirm(question)) return;
        busy(button, function () { return call('POST', '/products/prices', body).then(function (n) { percent.close(); return after(n); }); });
    }
    on(percentForm, 'submit', function (e) {
        e.preventDefault();
        var value = number(percentForm.percent.value);
        if (!value) { complain({ code: 'bad_percent' }); return; }
        changePrices($('.st-btn', percentForm), {
            percent: value, retail: percentForm.retail.checked, wholesale: percentForm.wholesale.checked,
            categoryId: percentForm.category.value || null, roundTo: Number(percentForm.roundTo.value)
        }, say('askPrices', value));
    });
    on($('[data-sp-reset-all]'), 'click', function (e) {
        changePrices(e.currentTarget, { percent: null, categoryId: percentForm.category.value || null }, say('askReset'));
    });

    // ---------------------------------------------------------------- the settings

    var TEXTS = ['name', 'slug', 'about', 'whatsApp', 'phone', 'address', 'currency', 'retailLevel', 'wholesaleLevel', 'wholesalePin'];
    var SWITCHES = ['ordersEnabled', 'syncPrices', 'syncStock', 'autoAdd', 'wholesaleEnabled'];

    function fillSettings() {
        var s = panel.settings;
        var levels = panel.levels.map(function (l) { return { text: l, value: l }; });
        options(settings.elements.retailLevel, words.auto, levels, s.retailLevel);
        options(settings.elements.wholesaleLevel, words.auto, levels, s.wholesaleLevel);
        $('[data-sp-levels]').hidden = !levels.length;
        $('[data-sp-used=retail]').textContent = panel.usedRetailLevel ? say('usedLevel', panel.usedRetailLevel) : '';
        $('[data-sp-used=wholesale]').textContent = panel.usedWholesaleLevel ? say('usedLevel', panel.usedWholesaleLevel) : '';
        // (form.elements: "name" on the form itself is the form's own name)
        TEXTS.forEach(function (n) { settings.elements[n].value = s[n] || ''; });
        SWITCHES.forEach(function (n) { settings.elements[n].checked = s[n]; });
        var logo = $('[data-sp-logo]');
        logo.hidden = !panel.logo;
        if (panel.logo) logo.src = pictureUrl(panel.logo);
        $('[data-sp-logo-off]').hidden = !panel.logo;
        settingsDirty = false;
    }

    on(settings, 'input', function (e) { if (e.target.name) settingsDirty = true; });
    on(settings, 'submit', function (e) {
        e.preventDefault();
        var changes = {};
        TEXTS.forEach(function (n) { changes[n] = settings.elements[n].value.trim() || null; });
        SWITCHES.forEach(function (n) { changes[n] = settings.elements[n].checked; });
        if (panel.settings.isEnabled && changes.slug !== panel.settings.slug && !confirm(say('askSlug'))) return;
        busy($('.st-btn', settings), function () { return saveSettings(changes).then(function (p) { show(p); toast(say('saved')); return load(); }); });
    });
    on(window, 'beforeunload', function (e) { if (settingsDirty) { e.preventDefault(); e.returnValue = say('askLeave'); } });

    function setLogo(data) { return call('PUT', '/logo', { data: data }).then(function (p) { show(p, settingsDirty); if (settingsDirty) paintLogo(); toast(say('saved')); }); }
    function paintLogo() {
        var logo = $('[data-sp-logo]');
        logo.hidden = !panel.logo;
        if (panel.logo) logo.src = pictureUrl(panel.logo);
        $('[data-sp-logo-off]').hidden = !panel.logo;
    }
    on($('[data-sp-logo-file]'), 'change', function (e) {
        var file = e.target.files[0];
        e.target.value = '';
        if (file) shrink(file, 400).then(function (data) { return setLogo(bytesOf(data)); }).catch(complain);
    });
    on($('[data-sp-logo-off]'), 'click', function (e) { busy(e.currentTarget, function () { return setLogo(null); }); });

    function fillCategories() {
        var box = $('[data-sp-categories]');
        box.textContent = '';
        panel.categories.forEach(function (c) {
            var li = make('li'), input = make('input', null, 'st-input');
            input.value = c.name;
            input.maxLength = 100;
            input.setAttribute('aria-label', c.name);
            on(input, 'change', function () {
                call('PUT', '/categories/' + c.id, { name: input.value }).then(function () { toast(say('saved')); return reload(settingsDirty); })
                    .catch(function (error) { input.value = c.name; complain(error); });
            });
            li.append(input, make('small', c.products + ' ' + words.products));
            box.append(li);
        });
    }
    on($('[data-sp-add-category]'), 'submit', function (e) {
        e.preventDefault();
        var target = e.currentTarget;
        busy($('button', target), function () {
            return call('POST', '/categories', { name: target.elements.name.value }).then(function () { target.reset(); toast(say('saved')); return reload(settingsDirty); });
        });
    });

    // ---------------------------------------------------------------- start

    reload().then(function () {
        $('[data-sp-loading]').hidden = true;
        $('[data-sp-body]').hidden = false;
        root.removeAttribute('aria-busy');
        if (!panel.counts.onSite && panel.counts.notAdded && panel.imported) query.view = 'new';
        loadOrders(true);
        return load();
    }).catch(function (error) { $('[data-sp-loading]').textContent = say(error.code || 'failed'); });
})();
