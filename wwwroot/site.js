/*
 * All the script of the public pages, which are plain server-rendered HTML with no Blazor connection.
 * Clicks are handled once, on the document, through `data-*` attributes: switching the language replaces the whole
 * content of the page, and nothing has to be wired up again.
 */
(function () {
    'use strict';

    var root = document.documentElement;
    var reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
    var LANG_COOKIE = 'fx-lang';
    var THEME_KEY = 'fx-theme';
    var THEME_COLORS = { light: '#f8fafe', dark: '#060f22' };

    // ---- language

    function readCookie(name) {
        var match = document.cookie.match(new RegExp('(?:^|; )' + name + '=([^;]*)'));
        return match ? decodeURIComponent(match[1]) : null;
    }

    // Fetches the page in the other language and swaps the content in place: the visitor stays where they were on the
    // page, and whatever they had open stays open. The content fades out for a beat to hide the swap.
    function switchLanguage(button) {
        var lang = button.getAttribute('data-fx-lang') === 'en' ? 'en' : 'ar';
        document.cookie = LANG_COOKIE + '=' + lang + '; path=/; max-age=31536000; samesite=lax';

        // ?lang= wins over the cookie on the server, so it has to go for the choice to count.
        var url = new URL(location.href);
        url.searchParams.delete('lang');

        button.setAttribute('aria-busy', 'true');
        fetch(url.href, { credentials: 'same-origin', cache: 'no-store' })
            .then(function (response) { return response.text(); })
            .then(function (html) {
                root.classList.add('fx-swapping');
                return new Promise(function (resolve) { setTimeout(resolve, 140, html); });
            })
            .then(function (html) {
                var next = new DOMParser().parseFromString(html, 'text/html');
                var content = next.querySelector('.fx');
                if (!content) throw new Error('Not a page of this site');

                paintPictures(content, root.getAttribute('data-theme'));
                var open = openWidgets();
                layOutAll();
                root.classList.add('fx-swapped');
                document.querySelector('.fx').replaceWith(content);
                root.setAttribute('lang', next.documentElement.getAttribute('lang'));
                root.setAttribute('dir', next.documentElement.getAttribute('dir'));
                document.title = next.title;
                history.replaceState(null, '', url.href);

                scan();
                reopenWidgets(open);
                document.querySelector('[data-fx-lang]').focus({ preventScroll: true });
                requestAnimationFrame(function () {
                    requestAnimationFrame(function () { root.classList.remove('fx-swapping'); });
                });
            })
            .catch(function () {
                // Offline or an error page: let the browser load the page itself, in the language just chosen.
                history.replaceState(null, '', url.href);
                location.reload();
            });
    }

    // A page brought back by the Back button is shown as it was left: bring it up to date with a choice made since.
    window.addEventListener('pageshow', function (e) {
        if (!e.persisted) return;

        var lang = readCookie(LANG_COOKIE);
        if (lang && lang !== root.getAttribute('lang') && !new URL(location.href).searchParams.has('lang')) {
            location.reload();
            return;
        }

        var theme = null;
        try { theme = localStorage.getItem(THEME_KEY); } catch (err) { /* private mode */ }
        if (theme && theme !== root.getAttribute('data-theme')) applyTheme(theme);
    });

    // ---- theme

    // Pictures of the program come light and dark: the page loads the one of its theme.
    function paintPictures(page, theme) {
        page.querySelectorAll('source[data-fx-dark]').forEach(function (dark) { dark.media = theme === 'dark' ? 'all' : 'not all'; });
    }

    function applyTheme(theme) {
        root.setAttribute('data-theme', theme);
        paintPictures(document, theme);
        try { localStorage.setItem(THEME_KEY, theme); } catch (e) { /* private mode: the choice just isn't remembered */ }

        var metas = document.querySelectorAll('meta[name="theme-color"]');
        for (var i = 0; i < metas.length; i++) {
            metas[i].removeAttribute('media');
            metas[i].setAttribute('content', THEME_COLORS[theme]);
        }
    }

    function toggleTheme(button) {
        var next = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';

        if (!document.startViewTransition || reduceMotion.matches) {
            applyTheme(next);
            return;
        }

        // Circular reveal growing from the button that was pressed.
        var rect = button.getBoundingClientRect();
        var x = rect.left + rect.width / 2;
        var y = rect.top + rect.height / 2;
        var radius = Math.hypot(Math.max(x, innerWidth - x), Math.max(y, innerHeight - y));
        root.style.setProperty('--fx-vx', x + 'px');
        root.style.setProperty('--fx-vy', y + 'px');
        root.style.setProperty('--fx-vr', radius + 'px');

        document.startViewTransition(function () { applyTheme(next); });
    }

    // ---- mobile menu

    function setMenu(open) {
        if (open) root.setAttribute('data-menu-open', '');
        else root.removeAttribute('data-menu-open');

        var burger = document.querySelector('[data-fx-menu]');
        if (burger) burger.setAttribute('aria-expanded', open ? 'true' : 'false');
    }

    // ---- clicks

    document.addEventListener('click', function (e) {
        var target = e.target;
        if (!target || !target.closest) return;

        var themeButton = target.closest('[data-fx-theme]');
        if (themeButton) {
            toggleTheme(themeButton);
            return;
        }

        var languageButton = target.closest('[data-fx-lang]');
        if (languageButton) switchLanguage(languageButton);

        if (target.closest('[data-fx-menu]')) {
            setMenu(!root.hasAttribute('data-menu-open'));
            return;
        }

        // Clicking outside the open mobile menu closes it.
        if (root.hasAttribute('data-menu-open') && !target.closest('.fx-nav__menu')) setMenu(false);

        clickWidgets(target);
    });

    // Smooth in-page anchors, without a history entry per section.
    document.addEventListener('click', function (e) {
        if (e.defaultPrevented || e.button !== 0 || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;

        var link = e.target && e.target.closest && e.target.closest('a[href^="#"]');
        if (!link) return;

        var id = link.getAttribute('href').slice(1);
        var section = id && id !== 'top' ? document.getElementById(id) : null;
        if (id && id !== 'top' && !section) return;

        e.preventDefault();
        e.stopPropagation();

        var behavior = reduceMotion.matches ? 'auto' : 'smooth';
        if (section) section.scrollIntoView({ behavior: behavior, block: 'start' });
        else window.scrollTo({ top: 0, behavior: behavior });

        try { history.replaceState(null, '', location.pathname + location.search + (section ? '#' + id : '')); } catch (err) { /* ignore */ }

        if (link.closest('.fx-nav__menu')) setMenu(false);
    }, true);

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape' && root.hasAttribute('data-menu-open')) setMenu(false);

        if (!document.querySelector('.fx-lightbox')) return;
        // In Arabic the "forward" direction is leftwards, so the arrow keys follow the reading direction.
        var rtl = root.getAttribute('dir') === 'rtl';
        if (e.key === 'Escape') closeLightbox();
        else if (e.key === (rtl ? 'ArrowLeft' : 'ArrowRight')) step(1);
        else if (e.key === (rtl ? 'ArrowRight' : 'ArrowLeft')) step(-1);
    });

    window.addEventListener('resize', function () {
        if (root.hasAttribute('data-menu-open') && window.innerWidth > 900) setMenu(false);
    });

    // ---- scroll state

    var scrollTicking = false;
    var pageHeight = 0;

    // Noted whenever it changes: asking for the height at the wrong moment makes the browser lay the page out on the spot.
    var heightObserver = 'ResizeObserver' in window
        ? new ResizeObserver(function () {
            pageHeight = root.scrollHeight;
            updateScroll();
        })
        : null;

    function updateScroll() {
        scrollTicking = false;
        var y = window.pageYOffset || root.scrollTop || 0;
        var max = (heightObserver ? pageHeight : root.scrollHeight) - window.innerHeight;
        // Set on the bar itself: on the page's root it restyled every element of the page on each step.
        document.querySelector('.fx-progress').style.setProperty('--fx-scroll', max > 0 ? Math.min(1, y / max).toFixed(4) : '0');
        root.toggleAttribute('data-scrolled', y > 8);
        root.toggleAttribute('data-fab', y > 700);
    }

    window.addEventListener('scroll', function () {
        if (scrollTicking) return;
        scrollTicking = true;
        requestAnimationFrame(updateScroll);
    }, { passive: true });

    // ---- reveal on scroll

    // Switching the language replaces every element with its twin: the ones already revealed (known by their position in
    // the page) appear at once instead of playing their entrance again.
    var revealed = new Set();

    function keyOf(el) {
        var parts = [];
        for (var node = el; node && node !== document.body; node = node.parentElement) {
            if (node.id) { parts.push('#' + node.id); break; }
            if (!node.parentElement) break;
            parts.push(Array.prototype.indexOf.call(node.parentElement.children, node));
        }
        return parts.reverse().join('/');
    }

    var revealObserver = 'IntersectionObserver' in window
        ? new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (!entry.isIntersecting) return;
                entry.target.setAttribute('data-in', '');
                revealed.add(entry.target.__fxKey);
                revealObserver.unobserve(entry.target);
            });
        }, { rootMargin: '0px 0px -8% 0px', threshold: 0.08 })
        : null;

    function registerReveal(el) {
        el.setAttribute('data-fx-r', '');
        el.__fxKey = keyOf(el);

        if (!revealObserver || reduceMotion.matches) {
            el.setAttribute('data-in', '');
            el.setAttribute('data-instant', '');
        } else if (revealed.has(el.__fxKey)) {
            el.setAttribute('data-in', '');
            el.setAttribute('data-instant', '');
        } else {
            revealObserver.observe(el);
        }
    }

    // ---- scroll-spy

    var spyObserver = 'IntersectionObserver' in window
        ? new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (!entry.isIntersecting) return;
                var active = entry.target.getAttribute('data-spy');
                var links = document.querySelectorAll('[data-spy-link]');
                for (var i = 0; i < links.length; i++) {
                    var on = links[i].getAttribute('data-spy-link') === active;
                    if (on) { links[i].setAttribute('data-active', ''); links[i].setAttribute('aria-current', 'true'); }
                    else { links[i].removeAttribute('data-active'); links[i].removeAttribute('aria-current'); }
                }
            });
        }, { rootMargin: '-45% 0px -50% 0px', threshold: 0 })
        : null;

    // ---- endless animations

    // They only run in the parts that are on the screen (--fx-play in site.css). The title's moving colour is watched on its
    // own: the browser has to redraw it frame by frame.
    var liveObserver = 'IntersectionObserver' in window
        ? new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) { entry.target.toggleAttribute('data-live', entry.isIntersecting); });
        })
        : null;

    // ---- parts below the first screen

    // On a phone site.css leaves them out of the first layout: they follow here, one at a time, after the page and its fonts.
    // Whatever needs exact positions calls layOutAll first (links to a part of the page: App.razor's inline script).
    // The timeout is needed: while the title's colour moves, a slow phone is never idle.
    function whenIdle(work) {
        if (window.requestIdleCallback) requestIdleCallback(work, { timeout: 250 });
        else setTimeout(work, 100);
    }

    function layOutAll() {
        root.classList.remove('fx-top');
    }

    function layOutRest() {
        var part = root.classList.contains('fx-top')
            && document.querySelector('.fx-main > :nth-child(n + 3):not([data-laid]), .fx-footer:not([data-laid])');
        if (!part) {
            layOutAll();
            return;
        }

        part.setAttribute('data-laid', '');
        requestAnimationFrame(function () { whenIdle(layOutRest); });
    }

    window.addEventListener('load', function () { document.fonts.ready.then(layOutRest); });

    // ---- new content

    function scan() {
        var pending = document.querySelectorAll('[data-reveal]:not([data-fx-r])');
        for (var i = 0; i < pending.length; i++) registerReveal(pending[i]);

        if (spyObserver) {
            var sections = document.querySelectorAll('[data-spy]:not([data-fx-s])');
            for (var j = 0; j < sections.length; j++) {
                sections[j].setAttribute('data-fx-s', '');
                spyObserver.observe(sections[j]);
            }
        }

        var stage = document.querySelector('.fx-stage__view');
        if (stage && galleryObserver) galleryObserver.observe(stage);

        document.querySelectorAll('.fx-main > *, .fx-grad').forEach(function (part) {
            if (liveObserver) liveObserver.observe(part);
            else part.setAttribute('data-live', '');
        });

        if (heightObserver) heightObserver.observe(document.querySelector('.fx'));
        else updateScroll();
    }

    // ---- screenshots

    var gallery = { set: 'desktop', index: 0 };

    function loadPictures(pictures) {
        pictures.forEach(function (img) {
            if (!img.hasAttribute('data-srcset')) return;
            [img.previousElementSibling, img].forEach(function (el) {
                el.srcset = el.getAttribute('data-srcset');
                el.removeAttribute('data-srcset');
            });
        });
    }

    function picturesOf(set) {
        return document.querySelectorAll('#gallery [data-fx-set="' + set + '"] .fx-stage__img');
    }

    // Once the gallery is on the screen the rest of its pictures load, so switching between them is instant.
    var galleryObserver = 'IntersectionObserver' in window
        ? new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (!entry.isIntersecting) return;
                galleryObserver.unobserve(entry.target);
                loadPictures(picturesOf(gallery.set));
            });
        })
        : null;

    // Keeps the selected thumbnail in view inside its own scroller (the page itself never moves).
    function centerThumb(thumb) {
        var box = thumb.parentElement.getBoundingClientRect();
        var rect = thumb.getBoundingClientRect();
        thumb.parentElement.scrollBy({
            left: (rect.left + rect.width / 2) - (box.left + box.width / 2),
            behavior: reduceMotion.matches ? 'auto' : 'smooth'
        });
    }

    function select(buttons, isOn, attribute) {
        buttons.forEach(function (button, i) {
            var on = isOn(button, i);
            button.classList.toggle('is-active', on);
            button.setAttribute(attribute, on ? 'true' : 'false');
        });
    }

    function showShot(set, index) {
        var section = document.getElementById('gallery');
        var mobile = set === 'mobile';
        var thumbs = section.querySelectorAll('[data-fx-set="' + set + '"] [data-fx-shot]');
        var pictures = picturesOf(set);
        index = (index + thumbs.length) % thumbs.length;
        gallery = { set: set, index: index };

        section.querySelectorAll('[data-fx-set]').forEach(function (el) { el.hidden = el.getAttribute('data-fx-set') !== set; });
        section.querySelector('.fx-seg').classList.toggle('is-mobile', mobile);
        section.querySelector('.fx-stage').classList.toggle('fx-stage--phone', mobile);
        select(section.querySelectorAll('[data-fx-platform]'), function (b) { return b.getAttribute('data-fx-platform') === set; }, 'aria-selected');
        select(thumbs, function (b, i) { return i === index; }, 'aria-selected');

        loadPictures([pictures[index]]);
        pictures.forEach(function (img, i) { img.classList.toggle('is-active', i === index); });
        loadPictures(pictures);

        section.querySelector('.fx-stage__title').textContent = thumbs[index].querySelector('span').textContent;
        section.querySelector('.fx-stage__count').textContent = (index + 1) + ' / ' + thumbs.length;
        section.querySelector('.fx-stage__caption').textContent = thumbs[index].getAttribute('data-text');
        fillLightbox(thumbs[index], mobile);
        centerThumb(thumbs[index]);
    }

    function fillLightbox(thumb, mobile) {
        var box = document.querySelector('.fx-lightbox');
        if (!box) return;

        var title = thumb.querySelector('span').textContent;
        var img = box.querySelector('img');
        box.classList.toggle('fx-lightbox--phone', mobile);
        box.setAttribute('aria-label', title);
        img.src = thumb.getAttribute(root.getAttribute('data-theme') === 'dark' ? 'data-full-dark' : 'data-full');
        img.alt = title;
        box.querySelector('strong').textContent = title;
        box.querySelector('figcaption span').textContent = thumb.getAttribute('data-text');
    }

    function openLightbox(thumb, mobile) {
        layOutAll();
        var template = document.querySelector('[data-fx-lightbox]');
        template.parentElement.appendChild(template.content.cloneNode(true));
        fillLightbox(thumb, mobile);
        document.querySelector('.fx-lightbox').focus();
    }

    function closeLightbox() {
        document.querySelector('.fx-lightbox').remove();
        (screens.shown || document.querySelector('[data-fx-zoom]')).focus();
    }

    // ---- the page of all the screens (/screens)

    var screens = { set: 'desktop', shown: null };

    function showScreens(set) {
        screens.set = set;
        document.querySelectorAll('.fx-screens [data-fx-set]').forEach(function (el) { el.hidden = el.getAttribute('data-fx-set') !== set; });
        document.querySelector('.fx-seg').classList.toggle('is-mobile', set === 'mobile');
        select(document.querySelectorAll('[data-fx-screens]'), function (b) { return b.getAttribute('data-fx-screens') === set; }, 'aria-selected');
    }

    function step(by) {
        if (!screens.shown) {
            showShot(gallery.set, gallery.index + by);
            return;
        }

        var all = Array.from(document.querySelectorAll('[data-fx-set="' + screens.set + '"] [data-fx-screen]'));
        screens.shown = all[(all.indexOf(screens.shown) + by + all.length) % all.length];
        fillLightbox(screens.shown, screens.set === 'mobile');
    }

    // ---- videos

    // YouTube's player only loads once the visitor asks for a video.
    function playVideo(button) {
        var section = document.getElementById('video');
        var player = section.querySelector('.fx-player');
        var id = button.getAttribute('data-fx-video');
        var title = button.querySelector('strong').textContent;

        select(section.querySelectorAll('[data-fx-video]'), function (b) { return b === button; }, 'aria-current');
        section.querySelector('.fx-tuts__meta h3').textContent = title;
        section.querySelector('.fx-tuts__meta p').textContent = button.querySelector('small').textContent;
        section.querySelector('.fx-tuts__meta a').href = 'https://youtu.be/' + id;
        player.classList.toggle('fx-player--short', button.hasAttribute('data-short'));

        var shown = player.querySelector('.fx-player__poster, .fx-player__frame');
        if (shown.getAttribute('data-id') === id) return;

        var frame = player.querySelector('template').content.firstElementChild.cloneNode(true);
        frame.setAttribute('data-id', id);
        frame.title = title;
        frame.src = frame.getAttribute('data-src').replace('{id}', id);
        shown.replaceWith(frame);
    }

    // ---- questions

    // One answer is open at a time.
    function openQuestion(button) {
        document.querySelectorAll('[data-fx-question]').forEach(function (b) {
            b.setAttribute('aria-expanded', b === button ? 'true' : 'false');
            b.closest('.fx-acc__item').classList.toggle('is-open', b === button);
        });
    }

    // ---- the three of them together

    function clickWidgets(target) {
        var button;

        if ((button = target.closest('[data-fx-platform]'))) {
            if (button.getAttribute('data-fx-platform') !== gallery.set) showShot(button.getAttribute('data-fx-platform'), 0);
        } else if ((button = target.closest('[data-fx-shot]'))) {
            showShot(gallery.set, Number(button.getAttribute('data-fx-shot')));
        } else if ((button = target.closest('[data-fx-step]'))) {
            step(Number(button.getAttribute('data-fx-step')));
        } else if (target.closest('[data-fx-zoom]')) {
            openLightbox(document.querySelector('#gallery [data-fx-set="' + gallery.set + '"] [data-fx-shot].is-active'), gallery.set === 'mobile');
        } else if ((button = target.closest('[data-fx-screens]'))) {
            showScreens(button.getAttribute('data-fx-screens'));
        } else if ((button = target.closest('[data-fx-screen]'))) {
            screens.shown = button;
            openLightbox(button, screens.set === 'mobile');
        } else if (target.closest('.fx-lightbox') && !target.closest('.fx-lightbox__fig')) {
            closeLightbox();
        } else if (target.closest('[data-fx-play]')) {
            playVideo(document.querySelector('[data-fx-video].is-active'));
        } else if ((button = target.closest('[data-fx-video]'))) {
            playVideo(button);
        } else if ((button = target.closest('[data-fx-question]'))) {
            openQuestion(button.getAttribute('aria-expanded') === 'true' ? null : button);
        }
    }

    // What the visitor has open, to open the same in the other language's copy of the page.
    function openWidgets() {
        var question = document.querySelector('[data-fx-question][aria-expanded="true"]');
        var video = document.querySelector('.fx-player__frame');
        return { question: question && question.id, video: video && video.getAttribute('data-id') };
    }

    function reopenWidgets(open) {
        screens.shown = null;
        if (document.querySelector('.fx-screens')) showScreens(screens.set);
        if (!document.getElementById('gallery')) return;
        if (gallery.set !== 'desktop' || gallery.index) showShot(gallery.set, gallery.index);
        openQuestion(open.question && document.getElementById(open.question));
        if (open.video) playVideo(document.querySelector('[data-fx-video="' + open.video + '"]'));
    }

    // ---- pointer effects (spotlight, tilt)

    var tilted = null;

    function resetTilt() {
        if (!tilted) return;
        tilted.style.setProperty('--rx', '0deg');
        tilted.style.setProperty('--ry', '0deg');
        tilted = null;
    }

    document.addEventListener('pointermove', function (e) {
        if (e.pointerType === 'touch' || reduceMotion.matches || !e.target.closest) return;

        var spot = e.target.closest('[data-spot]');
        if (spot) {
            var box = spot.getBoundingClientRect();
            spot.style.setProperty('--mx', (e.clientX - box.left) + 'px');
            spot.style.setProperty('--my', (e.clientY - box.top) + 'px');
        }

        var tilt = e.target.closest('[data-tilt]');
        if (tilt) {
            var r = tilt.getBoundingClientRect();
            var px = (e.clientX - r.left) / r.width - 0.5;
            var py = (e.clientY - r.top) / r.height - 0.5;
            tilt.style.setProperty('--ry', (px * 7).toFixed(2) + 'deg');
            tilt.style.setProperty('--rx', (py * -6).toFixed(2) + 'deg');
            tilted = tilt;
        } else if (tilted) {
            resetTilt();
        }
    }, { passive: true });

    document.addEventListener('pointerleave', resetTilt);

    // ---- start

    paintPictures(document, root.getAttribute('data-theme'));
    scan();

    // Tells App.razor's inline script that everything above works in this browser; otherwise it shows the reveal-on-scroll
    // content as it is.
    window.fx = true;
})();
