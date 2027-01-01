(function (window) {
    'use strict';

    const GS_OPEN_HOUR = 9;
    const GS_CLOSE_HOUR = 17;
    const GS_DISPLAY_END_HOUR = 18;
    const GS_TOTAL_MINUTES = (GS_DISPLAY_END_HOUR - GS_OPEN_HOUR) * 60;

    function escapeHtml(str) {
        return String(str == null ? '' : str)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    function todayDateStr() {
        let d = new Date();
        let p = function (n) { return String(n).padStart(2, '0'); };
        return d.getFullYear() + '-' + p(d.getMonth() + 1) + '-' + p(d.getDate());
    }

    function shiftDateStr(dateStr, days) {
        let parts = String(dateStr || todayDateStr()).split('-');
        let d = new Date(Number(parts[0]), Number(parts[1]) - 1, Number(parts[2]));
        if (isNaN(d.getTime())) d = new Date();
        d.setDate(d.getDate() + days);
        let p = function (n) { return String(n).padStart(2, '0'); };
        return d.getFullYear() + '-' + p(d.getMonth() + 1) + '-' + p(d.getDate());
    }

    function formatHourLabel(hour24) {
        let ampm = hour24 >= 12 ? 'PM' : 'AM';
        let h = hour24 % 12 || 12;
        return h + ' ' + ampm;
    }

    function formatTimeFull(d) {
        let h = d.getHours();
        let ampm = h >= 12 ? 'PM' : 'AM';
        h = h % 12 || 12;
        let m = String(d.getMinutes()).padStart(2, '0');
        return String(h).padStart(2, '0') + ':' + m + ' ' + ampm;
    }

    function formatTimeCompact(d, includeMeridiem) {
        let h = d.getHours();
        let ampm = h >= 12 ? 'PM' : 'AM';
        h = h % 12 || 12;
        let m = d.getMinutes();
        let base = m === 0 ? String(h) : (h + ':' + String(m).padStart(2, '0'));
        return includeMeridiem ? (base + ' ' + ampm) : base;
    }

    function formatCompactRange(start, end) {
        let samePeriod = (start.getHours() >= 12) === (end.getHours() >= 12);
        return formatTimeCompact(start, !samePeriod) + '\u2013' + formatTimeCompact(end, true);
    }

    function assignLanes(items) {
        items.sort(function (a, b) {
            if (a.visStartMs !== b.visStartMs) return a.visStartMs - b.visStartMs;
            return b.visEndMs - a.visEndMs;
        });
        let laneEnds = [];
        for (let i = 0; i < items.length; i++) {
            let item = items[i];
            let lane = -1;
            for (let l = 0; l < laneEnds.length; l++) {
                if (laneEnds[l] <= item.visStartMs) {
                    lane = l;
                    break;
                }
            }
            if (lane === -1) {
                lane = laneEnds.length;
                laneEnds.push(item.visEndMs);
            } else {
                laneEnds[lane] = item.visEndMs;
            }
            item.lane = lane;
        }
        return Math.max(1, laneEnds.length);
    }

    function renderScheduleTimeline(container, opts) {
        let el = typeof container === 'string' ? document.querySelector(container) : container;
        if (!el) return;

        let dateStr = opts.date || todayDateStr();
        let parts = dateStr.split('-');
        let dayOpen = new Date(Number(parts[0]), Number(parts[1]) - 1, Number(parts[2]), GS_OPEN_HOUR, 0, 0, 0);
        let dayClose = new Date(Number(parts[0]), Number(parts[1]) - 1, Number(parts[2]), GS_CLOSE_HOUR, 0, 0, 0);

        let categories = (opts.categories || []).filter(function (c) { return !c.isDeleted; });
        let consoles = (opts.consoles || []).filter(function (c) { return !c.isDeleted; }).slice();
        let customers = opts.customers || [];
        let games = opts.games || [];
        let bookings = (opts.bookings || []).filter(function (b) {
            return !b.isDeleted && (b.bookingStatus === 'Pending' || b.bookingStatus === 'Confirmed');
        });
        let sessions = (opts.sessions || []).filter(function (s) {
            return !s.isDeleted && s.isActive;
        });

        consoles.sort(function (a, b) {
            if (a.categoryId !== b.categoryId) return a.categoryId - b.categoryId;
            return String(a.consoleNumber).localeCompare(String(b.consoleNumber));
        });

        function buildItem(raw, kind, con) {
            let start = new Date(raw.startTime);
            let end = new Date(raw.endTime);
            if (isNaN(start.getTime()) || isNaN(end.getTime()) || end <= start) return null;
            if (end <= dayOpen || start >= dayClose) return null;

            let visStartMs = Math.max(start.getTime(), dayOpen.getTime());
            let visEndMs = Math.min(end.getTime(), dayClose.getTime());
            let leftPct = ((visStartMs - dayOpen.getTime()) / 60000 / GS_TOTAL_MINUTES) * 100;
            let widthPct = ((visEndMs - visStartMs) / 60000 / GS_TOTAL_MINUTES) * 100;
            let cu = customers.find(function (c) { return c.id === raw.customerId; });
            let cuName = cu ? (cu.customerName || ('Customer #' + cu.id)) : ('Customer #' + raw.customerId);
            let game = kind === 'session' && raw.gameId ? games.find(function (g) { return g.id === raw.gameId; }) : null;
            let stateLabel = kind === 'session' ? (raw.isActive ? 'Active' : 'Ended') : raw.bookingStatus;
            let hrs = Math.round(((end - start) / 3600000) * 100) / 100;

            return {
                id: raw.id,
                kind: kind,
                consoleId: raw.consoleId,
                start: start,
                end: end,
                visStartMs: visStartMs,
                visEndMs: visEndMs,
                leftPct: leftPct,
                widthPct: Math.max(widthPct, 1.5),
                customerName: cuName,
                stateLabel: stateLabel,
                isPending: kind === 'booking' && raw.bookingStatus === 'Pending',
                tooltip: con.consoleNumber + ' · ' + (kind === 'session' ? 'Session' : 'Booking') + ' #' + raw.id + ' (' + stateLabel + ') · ' + cuName + (game ? ' · ' + game.title : '') + ' · ' + formatTimeFull(start) + ' → ' + formatTimeFull(end) + ' (' + hrs + ' hr)'
            };
        }

        let legendHtml =
            '<div class="flex flex-wrap items-center gap-4 border-b border-[#E5E7EB] px-5 py-3 text-xs font-medium text-[#111111]">' +
            '  <span class="inline-flex items-center gap-1.5"><span class="h-3 w-3 rounded-full border border-[#2CC9C8] bg-[#CCFBF1]"></span>Active</span>' +
            '  <span class="inline-flex items-center gap-1.5"><span class="h-3 w-3 rounded-full border border-[#3B82F6] bg-[#DBEAFE]"></span>Confirmed</span>' +
            '  <span class="inline-flex items-center gap-1.5"><span class="h-3 w-3 rounded-full border border-[#EAB308] bg-[#FEF9C3]"></span>Pending</span>' +
            '</div>';

        if (consoles.length === 0) {
            el.innerHTML = legendHtml + '<div class="px-5 py-10 text-center text-[13px] text-[#6B7280]">No consoles available yet. Add consoles first to view the schedule.</div>';
            return;
        }

        let hourHeaders = '';
        let gridLines = '';
        for (let h = GS_OPEN_HOUR; h < GS_DISPLAY_END_HOUR; h++) {
            let isFirst = h === GS_OPEN_HOUR;
            hourHeaders +=
                '<div class="min-w-0 whitespace-nowrap ' + (isFirst ? '' : 'border-l border-[#E5E7EB] ') + 'px-2 py-2.5 text-[11px] font-medium tabular-nums text-[#6B7280]">' +
                formatHourLabel(h) +
                '</div>';
            gridLines += '<div class="min-w-0 ' + (isFirst ? '' : 'border-l border-[#F3F4F6]') + '"></div>';
        }

        let laneHeight = 68;
        let rowsHtml = '';

        for (let i = 0; i < consoles.length; i++) {
            let con = consoles[i];
            let cat = categories.find(function (c) { return c.id === con.categoryId; });

            let items = [];
            for (let b = 0; b < bookings.length; b++) {
                if (bookings[b].consoleId === con.id) {
                    let item = buildItem(bookings[b], 'booking', con);
                    if (item) items.push(item);
                }
            }
            for (let s = 0; s < sessions.length; s++) {
                if (sessions[s].consoleId === con.id) {
                    let item = buildItem(sessions[s], 'session', con);
                    if (item) items.push(item);
                }
            }
            if (items.length === 0) continue;

            let laneCount = assignLanes(items);
            let rowHeight = laneCount * laneHeight + 12;

            let pillsHtml = '';
            for (let k = 0; k < items.length; k++) {
                let it = items[k];
                let topPx = 6 + it.lane * laneHeight;
                let pillStyle = '';
                let tagHtml = '';

                if (it.isPending) {
                    pillStyle = 'background-color:#FEF9C3;border:1px solid #EAB308;';
                    tagHtml = '<span class="inline-flex h-[22px] shrink-0 items-center rounded-full bg-white px-2.5 text-[11px] font-medium leading-none text-[#111111]">Pending</span>';
                } else if (it.kind === 'booking') {
                    pillStyle = 'background-color:#DBEAFE;border:1px solid #3B82F6;';
                    tagHtml = '<span class="inline-flex h-[22px] shrink-0 items-center rounded-full bg-white px-2.5 text-[11px] font-medium leading-none text-[#111111]">Confirmed</span>';
                } else {
                    pillStyle = 'background-color:#CCFBF1;border:1px solid #2CC9C8;';
                    tagHtml = '<span class="inline-flex h-[22px] shrink-0 items-center rounded-full bg-white px-2.5 text-[11px] font-medium leading-none text-[#111111]">Active</span>';
                }

                let kindLabel = it.kind === 'session' ? 'Session' : 'Booking';
                pillsHtml +=
                    '<button type="button" data-gs-kind="' + it.kind + '" data-gs-id="' + it.id + '" title="' + escapeHtml(it.tooltip) + '" ' +
                    'class="group absolute flex flex-col items-stretch text-left focus:outline-none" ' +
                    'style="left:calc(' + it.leftPct.toFixed(3) + '% + 2px);width:calc(' + it.widthPct.toFixed(3) + '% - 4px);top:' + topPx + 'px;">' +
                    '  <span class="mb-1 flex items-center gap-1 truncate px-1 text-[10px] font-medium leading-tight tabular-nums text-[#4B5563]">' +
                    '    <span class="truncate">' + escapeHtml(formatCompactRange(it.start, it.end)) + '</span>' +
                    '    <span class="text-[#9CA3AF]">&middot;</span>' +
                    '    <span class="shrink-0 text-[#6B7280]">' + kindLabel + '</span>' +
                    '  </span>' +
                    '  <span class="flex h-9 w-full items-center gap-2 overflow-hidden rounded-full px-2.5 text-[11px] font-medium text-[#111111] shadow-xs transition-all duration-150 group-hover:-translate-y-px group-hover:shadow-sm" ' +
                    'style="' + pillStyle + '">' +
                    tagHtml +
                    '    <span class="truncate">' + escapeHtml(it.customerName) + '</span>' +
                    '  </span>' +
                    '</button>';
            }

            rowsHtml +=
                '<div class="flex border-t border-[#E5E7EB]">' +
                '  <div class="sticky left-0 z-10 flex w-24 shrink-0 flex-col justify-center border-r border-[#E5E7EB] bg-white px-3 py-2">' +
                '    <span class="truncate text-[13px] font-semibold tabular-nums text-[#111111]">' + escapeHtml(con.consoleNumber) + '</span>' +
                '    <span class="mt-0.5 text-[11px] text-[#6B7280]">' + escapeHtml(cat ? cat.name : '—') + '</span>' +
                '  </div>' +
                '  <div class="relative grid flex-1 grid-cols-9 overflow-hidden" style="height:' + rowHeight + 'px;">' +
                gridLines +
                pillsHtml +
                '  </div>' +
                '</div>';
        }

        if (!rowsHtml) {
            el.innerHTML = legendHtml + '<div class="px-5 py-10 text-center text-[13px] text-[#6B7280]">No taken slots for this day.</div>';
            return;
        }

        el.innerHTML =
            legendHtml +
            '<div class="w-full overflow-x-auto">' +
            '  <div class="w-full min-w-[1400px]">' +
            '    <div class="flex bg-[#FAFAFA]">' +
            '      <div class="sticky left-0 z-10 w-24 shrink-0 border-r border-[#E5E7EB] bg-[#FAFAFA] px-3 py-2.5 text-xs font-medium text-[#6B7280]">Console</div>' +
            '      <div class="grid flex-1 grid-cols-9">' + hourHeaders + '</div>' +
            '    </div>' +
            rowsHtml +
            '  </div>' +
            '</div>';

        el.querySelectorAll('button[data-gs-kind]').forEach(function (btn) {
            btn.addEventListener('click', function () {
                let kind = btn.getAttribute('data-gs-kind');
                let id = Number(btn.getAttribute('data-gs-id'));
                if (kind === 'booking' && typeof opts.onBookingClick === 'function') {
                    opts.onBookingClick(id);
                } else if (kind === 'session' && typeof opts.onSessionClick === 'function') {
                    opts.onSessionClick(id);
                }
            });
        });
    }

    function ensureTabTransitionStyles() {
        if (typeof document === 'undefined' || document.getElementById('gs-tab-transition-styles')) return;
        let style = document.createElement('style');
        style.id = 'gs-tab-transition-styles';
        style.textContent =
            '.gs-tab-bar { position: relative; }' +
            '.gs-tab-bar > button { position: relative; z-index: 1; overflow: hidden; transition: color 260ms ease, transform 180ms ease; }' +
            '.gs-tab-bar > button:active { transform: scale(0.97); }' +
            '.gs-tab-indicator {' +
            '  position: absolute; bottom: -1px; left: 0; height: calc(100% - 1px); z-index: 0;' +
            '  border-radius: 0.75rem 0.75rem 0 0; border: 1px solid #E5E7EB; border-bottom-color: #FFFFFF;' +
            '  background: #FFFFFF; pointer-events: none;' +
            '  transition: transform 380ms cubic-bezier(0.34, 1.32, 0.64, 1), width 380ms cubic-bezier(0.34, 1.32, 0.64, 1);' +
            '}' +
            '@keyframes gsBtnDrop {' +
            '  0% { transform: scale(0); opacity: 0.45; }' +
            '  100% { transform: scale(2.8); opacity: 0; }' +
            '}' +
            '.gs-tab-drop {' +
            '  position: absolute; border-radius: 9999px; width: 48px; height: 48px; margin: -24px 0 0 -24px;' +
            '  background: radial-gradient(circle, rgba(44,201,200,0.45) 0%, rgba(17,17,17,0.12) 60%, transparent 100%);' +
            '  pointer-events: none; animation: gsBtnDrop 480ms cubic-bezier(0.22, 1, 0.36, 1) forwards;' +
            '}' +
            '@media (prefers-reduced-motion: reduce) { .gs-tab-indicator { transition: none !important; } .gs-tab-drop { animation: none !important; display: none; } }';
        document.head.appendChild(style);
    }

    function moveTabIndicator(tabBtn, withRipple) {
        let btn = typeof tabBtn === 'string' ? document.querySelector(tabBtn) : tabBtn;
        if (!btn || !btn.parentElement) return;
        ensureTabTransitionStyles();
        let bar = btn.parentElement;
        bar.classList.add('gs-tab-bar');

        let indicator = bar.querySelector('.gs-tab-indicator');
        if (!indicator) {
            indicator = document.createElement('span');
            indicator.className = 'gs-tab-indicator';
            bar.insertBefore(indicator, bar.firstChild);
            // Position immediately on initial load without sliding from 0.
            indicator.style.transition = 'none';
            indicator.style.width = btn.offsetWidth + 'px';
            indicator.style.height = btn.offsetHeight + 'px';
            indicator.style.transform = 'translateX(' + btn.offsetLeft + 'px)';
            void indicator.offsetWidth;
            indicator.style.transition = '';
            return;
        }

        indicator.style.width = btn.offsetWidth + 'px';
        indicator.style.height = btn.offsetHeight + 'px';
        indicator.style.transform = 'translateX(' + btn.offsetLeft + 'px)';

        if (withRipple) {
            let drop = document.createElement('span');
            drop.className = 'gs-tab-drop';
            drop.style.left = '50%';
            drop.style.top = '50%';
            btn.appendChild(drop);
            setTimeout(function () { if (drop.parentNode) drop.parentNode.removeChild(drop); }, 500);
        }
    }

    function closeInfoModal() {
        let modal = document.getElementById('gsInfoModal');
        if (modal) modal.classList.add('hidden');
    }

    function showInfoModal(opts) {
        if (typeof document === 'undefined') return;
        let modal = document.getElementById('gsInfoModal');
        if (!modal) {
            modal = document.createElement('div');
            modal.id = 'gsInfoModal';
            modal.className = 'fixed inset-0 z-50 m-0 hidden flex h-full w-full items-center justify-center bg-black/40 p-4';
            modal.addEventListener('click', function (e) {
                if (e.target === modal) closeInfoModal();
            });
            document.addEventListener('keydown', function (e) {
                if (e.key === 'Escape') closeInfoModal();
            });
            document.body.appendChild(modal);
        }

        let rowsHtml = (opts.rows || []).map(function (r) {
            return '<div class="flex items-center justify-between gap-4">' +
                '<span class="text-[#6B7280]">' + escapeHtml(r.label) + '</span>' +
                '<span class="text-right font-medium text-[#111111] ' + (r.tabular ? 'tabular-nums' : '') + '">' + escapeHtml(r.value) + '</span>' +
                '</div>';
        }).join('');

        let actionHtml = opts.actionHref && opts.actionLabel
            ? '<a href="' + escapeHtml(opts.actionHref) + '" class="inline-flex items-center justify-center rounded-full bg-[#111111] px-4 py-2 text-xs font-medium text-white transition-colors duration-300 hover:bg-[#2CC9C8]">' + escapeHtml(opts.actionLabel) + '</a>'
            : '';

        modal.innerHTML =
            '<section class="max-h-[90vh] w-full max-w-md overflow-y-auto rounded-2xl border border-[#E5E7EB] bg-white shadow-xl">' +
            '  <div class="flex items-start justify-between gap-3 p-5">' +
            '    <div class="min-w-0">' +
            '      <div class="flex flex-wrap items-center gap-2">' +
            '        <h2 class="text-[15px] font-semibold text-[#111111]">' + escapeHtml(opts.title || 'Details') + '</h2>' +
            (opts.badgeHtml || '') +
            '      </div>' +
            (opts.subtitle ? '<p class="mt-0.5 text-[13px] text-[#6B7280]">' + escapeHtml(opts.subtitle) + '</p>' : '') +
            '    </div>' +
            '    <button type="button" data-gs-modal-close title="Close" aria-label="Close" class="flex h-8 w-8 shrink-0 items-center justify-center rounded-[10px] text-[#4B5563] transition-colors duration-200 hover:bg-[#F3F4F6] hover:text-[#111111]">' +
            '      <i class="hgi-stroke hgi-cancel-01 text-[16px]"></i>' +
            '    </button>' +
            '  </div>' +
            '  <div class="space-y-3 border-t border-[#E5E7EB] p-5 text-[13px]">' + rowsHtml + '</div>' +
            '  <div class="flex items-center justify-end gap-2 border-t border-[#E5E7EB] p-4">' +
            '    <button type="button" data-gs-modal-close class="rounded-full border border-[#E5E7EB] bg-white px-4 py-2 text-xs font-medium text-[#4B5563] transition-colors duration-200 hover:border-[#D1D5DB] hover:bg-[#F3F4F6] hover:text-[#111111]">Close</button>' +
            actionHtml +
            '  </div>' +
            '</section>';

        modal.querySelectorAll('[data-gs-modal-close]').forEach(function (btn) {
            btn.addEventListener('click', closeInfoModal);
        });
        modal.classList.remove('hidden');
    }

    window.GSTheme = {
        todayDateStr: todayDateStr,
        shiftDateStr: shiftDateStr,
        renderScheduleTimeline: renderScheduleTimeline,
        moveTabIndicator: moveTabIndicator,
        showInfoModal: showInfoModal
    };
})(window);
