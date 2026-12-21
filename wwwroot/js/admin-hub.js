/* Admin paneli SignalR istemcisi: bağlantı durumu, çevrimiçi sayaç, canlı bildirim + sayaç + aktivite listesi.
   Sunucu olayları yalnızca "Admins" grubuna gönderilir (GeneralHub / AdminNotifier). */
(function () {
  'use strict';
  if (typeof signalR === 'undefined') return;

  var statusEl = document.getElementById('hubStatus');
  var usersEl = document.getElementById('onlineUsers');
  var adminsEl = document.getElementById('onlineAdmins');

  function setStatus(cls, text) {
    if (!statusEl) return;
    statusEl.className = 'hub-status ' + cls;
    statusEl.querySelector('span').textContent = text;
  }

  function setText(el, v) {
    if (!el) return;
    if (el.textContent !== String(v)) { el.textContent = v; el.classList.remove('flash-up'); void el.offsetWidth; el.classList.add('flash-up'); }
  }

  function esc(s) { var d = document.createElement('div'); d.textContent = s == null ? '' : s; return d.innerHTML; }

  // Sayaçlar: [data-stat="totalExams"] gibi alanları günceller
  function applyStats(s) {
    if (!s) return;
    var ratio = s.totalExams === 0 ? 0 : Math.round(s.publishedExams * 100 / s.totalExams);
    var map = {
      totalExams: s.totalExams, totalQuestions: s.totalQuestions, totalCategories: s.totalCategories,
      totalUsers: s.totalUsers, draftExams: s.draftExams, totalAttempts: s.totalAttempts,
      passRate: s.passRate, publishRatio: ratio
    };
    Object.keys(map).forEach(function (k) {
      document.querySelectorAll('[data-stat="' + k + '"]').forEach(function (el) { setText(el, map[k]); });
    });
    var bar = document.getElementById('ratioBar');
    if (bar) bar.style.width = ratio + '%';
  }

  function prependFeed(a) {
    var list = document.getElementById('activityFeed');
    if (!list) return;
    var empty = document.getElementById('feedEmpty');
    if (empty) empty.remove();

    var li = document.createElement('li');
    li.className = 'f-new';
    li.innerHTML =
      '<div class="f-ico" style="background:' + esc(a.color) + '22;color:' + esc(a.color) + '"><i class="' + esc(a.icon) + '"></i></div>' +
      '<div class="flex-grow-1"><div class="f-title">' + esc(a.title) + '</div><div class="f-msg">' + esc(a.message) + '</div></div>' +
      '<div class="f-time">' + esc(a.time) + '</div>';
    list.insertBefore(li, list.firstChild);
    while (list.children.length > 20) list.removeChild(list.lastChild);
  }

  function onActivity(a) {
    if (!a) return;
    applyStats(a.stats);
    prependFeed(a);
    if (typeof window.toast === 'function') window.toast('success', a.title + ': ' + a.message);
  }

  var connection = new signalR.HubConnectionBuilder()
    .withUrl('/general-hub')
    .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
    .build();

  connection.on('OnlineCountChanged', function (c) { setText(usersEl, c.users); setText(adminsEl, c.admins); });
  connection.on('ExamCompleted', onActivity);
  connection.on('UserRegistered', onActivity);
  connection.on('DashboardChanged', onActivity);

  connection.onreconnecting(function () { setStatus('hub-reconnecting', 'Yeniden bağlanıyor...'); });
  connection.onreconnected(function () { setStatus('hub-connected', 'Bağlı'); });
  connection.onclose(function () { setStatus('hub-disconnected', 'Bağlantı yok'); setTimeout(start, 5000); });

  function start() {
    setStatus('hub-connecting', 'Bağlanıyor...');
    connection.start()
      .then(function () { setStatus('hub-connected', 'Bağlı'); })
      .catch(function () { setStatus('hub-disconnected', 'Bağlantı yok'); setTimeout(start, 5000); });
  }
  start();
})();
