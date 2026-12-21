/* Vitrin: kategoriye göre filtre + canlı arama (sayfa yenilenmeden) */
(function () {
  var cards = document.querySelectorAll('.exam-item');
  var chips = document.querySelectorAll('.chip');
  var search = document.getElementById('examSearch');
  var empty = document.getElementById('emptyMsg');
  var count = document.getElementById('shownCount');
  var root = document.getElementById('catalogRoot');
  var cat = (root && root.getAttribute('data-initial-cat')) || 'all';
  chips.forEach(function (c) { c.classList.toggle('active', c.dataset.cat === cat); });

  function apply() {
    var q = (search.value || '').toLocaleLowerCase('tr-TR').trim();
    var shown = 0;
    cards.forEach(function (c) {
      var ok = (cat === 'all' || c.dataset.cat === cat) && (!q || c.dataset.text.indexOf(q) > -1);
      c.classList.toggle('d-none', !ok);
      if (ok) shown++;
    });
    if (empty) empty.classList.toggle('d-none', shown > 0);
    if (count) count.textContent = shown;
  }

  chips.forEach(function (ch) {
    ch.addEventListener('click', function () {
      chips.forEach(function (x) { x.classList.remove('active'); });
      ch.classList.add('active');
      cat = ch.dataset.cat;
      apply();
    });
  });
  if (search) search.addEventListener('input', apply);
  apply();
})();
