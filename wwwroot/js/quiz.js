/* Sınav çözme ekranı: geri sayım, soru paleti, ilerleme, otomatik kayıt, otomatik gönderim.
   Not: Doğru cevap bu sayfaya HİÇ gönderilmez; puanlama sunucudadır. */
(function () {
  'use strict';
  var root = document.getElementById('quizRoot');
  if (!root) return;

  var remaining = parseInt(root.getAttribute('data-remaining'), 10) || 0;
  var startedAt = performance.now();
  var attemptId = root.getAttribute('data-attempt');
  var saveUrl = root.getAttribute('data-save-url');
  var token = (document.querySelector('#af input[name="__RequestVerificationToken"]') || {}).value;

  var form = document.getElementById('submitForm');
  var questions = Array.prototype.slice.call(document.querySelectorAll('.qz-question'));
  var pals = Array.prototype.slice.call(document.querySelectorAll('.qz-pal'));
  var timerEl = document.getElementById('qzTimer');
  var timerText = document.getElementById('qzTimerText');
  var progressBar = document.getElementById('qzProgressBar');
  var answeredEl = document.getElementById('qzAnswered');
  var prevBtn = document.getElementById('btnPrev');
  var nextBtn = document.getElementById('btnNext');
  var counterEl = document.getElementById('qzCounter');
  var cur = 0;
  var submitting = false;

  function isAnswered(q) { return !!q.querySelector('input[type=radio]:checked'); }
  function answeredCount() { return questions.filter(isAnswered).length; }

  function refresh() {
    var n = answeredCount();
    if (answeredEl) answeredEl.textContent = n;
    if (progressBar) progressBar.style.width = (questions.length ? n * 100 / questions.length : 0) + '%';
    pals.forEach(function (p, i) {
      p.classList.toggle('answered', isAnswered(questions[i]));
      p.classList.toggle('current', i === cur);
    });
  }

  function show(i) {
    if (i < 0 || i >= questions.length) return;
    cur = i;
    questions.forEach(function (q, k) { q.classList.toggle('active', k === i); });
    if (prevBtn) prevBtn.disabled = i === 0;
    if (nextBtn) nextBtn.classList.toggle('d-none', i === questions.length - 1);
    var fin = document.getElementById('btnFinishInline');
    if (fin) fin.classList.toggle('d-none', i !== questions.length - 1);
    if (counterEl) counterEl.textContent = (i + 1) + ' / ' + questions.length;
    refresh();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  function save(questionId, option) {
    if (!saveUrl) return;
    var body = new URLSearchParams();
    body.append('attemptId', attemptId);
    body.append('questionId', questionId);
    body.append('option', option || '');
    fetch(saveUrl, {
      method: 'POST',
      headers: { 'RequestVerificationToken': token, 'Content-Type': 'application/x-www-form-urlencoded' },
      body: body.toString(),
      credentials: 'same-origin'
    }).catch(function () { /* ağ hatası: son gönderimde cevaplar zaten form ile gider */ });
  }

  questions.forEach(function (q) {
    var qid = q.getAttribute('data-qid');
    q.querySelectorAll('input[type=radio]').forEach(function (r) {
      r.addEventListener('change', function () { refresh(); save(qid, r.value); });
    });
    var clear = q.querySelector('.js-clear');
    if (clear) clear.addEventListener('click', function () {
      q.querySelectorAll('input[type=radio]').forEach(function (r) { r.checked = false; });
      refresh(); save(qid, '');
    });
  });

  pals.forEach(function (p, i) { p.addEventListener('click', function () { show(i); }); });
  if (prevBtn) prevBtn.addEventListener('click', function () { show(cur - 1); });
  if (nextBtn) nextBtn.addEventListener('click', function () { show(cur + 1); });

  document.addEventListener('keydown', function (ev) {
    if (ev.target && /input|textarea/i.test(ev.target.tagName) && ev.target.type !== 'radio') return;
    if (ev.key === 'ArrowRight') show(cur + 1);
    if (ev.key === 'ArrowLeft') show(cur - 1);
  });

  // ---- Geri sayım (sunucudan gelen kalan süre + yerel geçen süre) ----
  function pad(n) { return n < 10 ? '0' + n : '' + n; }
  function submitNow() {
    if (submitting) return;
    submitting = true;
    window.removeEventListener('beforeunload', guard);
    form.submit();
  }
  function tick() {
    var left = Math.max(0, Math.ceil(remaining - (performance.now() - startedAt) / 1000));
    var h = Math.floor(left / 3600), m = Math.floor((left % 3600) / 60), s = left % 60;
    if (timerText) timerText.textContent = (h > 0 ? pad(h) + ':' : '') + pad(m) + ':' + pad(s);
    if (timerEl) {
      timerEl.classList.toggle('warn', left <= 300 && left > 60);
      timerEl.classList.toggle('danger', left <= 60);
    }
    if (left <= 0) { clearInterval(timerId); submitNow(); }
  }
  var timerId = setInterval(tick, 500);
  tick();

  // ---- Bitirme onay modalı ----
  var modalEl = document.getElementById('finishModal');
  var modal = modalEl && window.bootstrap ? new bootstrap.Modal(modalEl) : null;
  function openFinish() {
    var n = answeredCount();
    var a = document.getElementById('mAnswered'), b = document.getElementById('mBlank');
    if (a) a.textContent = n;
    if (b) b.textContent = questions.length - n;
    if (modal) modal.show(); else if (confirm('Sınavı bitirmek istiyor musunuz?')) submitNow();
  }
  document.querySelectorAll('.js-finish').forEach(function (b) { b.addEventListener('click', openFinish); });
  var confirmBtn = document.getElementById('btnConfirmFinish');
  if (confirmBtn) confirmBtn.addEventListener('click', submitNow);

  function guard(ev) { if (!submitting) { ev.preventDefault(); ev.returnValue = ''; } }
  window.addEventListener('beforeunload', guard);

  show(0);
})();
