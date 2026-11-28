/* Sınav Ekle/Düzenle - canlı kart önizlemesi */
(function ($) {
  var diffMap = { 'Kolay': 'success', 'Orta': 'warning', 'Zor': 'danger' };

  function render() {
    var title = $('#Title').val() || 'Sınav Başlığı';
    var desc = $('#Description').val() || 'Sınav açıklaması burada görünecek...';
    var dur = $('#DurationMinutes').val() || 0;
    var pass = $('#PassingScore').val() || 0;
    var diff = $('input[name="Difficulty"]:checked').val() || 'Orta';
    var $opt = $('#CategoryId option:selected');
    var color = $opt.data('color') || '#64748b';
    var icon = $opt.data('icon') || 'fas fa-folder';
    var catName = ($opt.val() && $opt.val() !== '0') ? $opt.text() : 'Kategori seçilmedi';
    var published = $('#IsPublished').is(':checked');

    $('#pv-title').text(title);
    $('#pv-desc').text(desc);
    $('#pv-dur').text(dur + ' dk');
    $('#pv-pass').text('Geçme: ' + pass + ' puan');
    $('#pv-bar').css('background', color);
    $('#pv-ico').attr('class', 'ico').css({ background: color + '22', color: color }).html('<i class="' + icon + '"></i>');
    $('#pv-cat').text(catName).css({ background: color + '22', color: color });
    $('#pv-diff').text(diff).attr('class', 'badge-soft badge-soft-' + (diffMap[diff] || 'secondary'));
    $('#pv-status').html(published
      ? '<span class="badge-soft badge-soft-success"><i class="fa-solid fa-circle-check"></i> Yayında</span>'
      : '<span class="badge-soft badge-soft-secondary"><i class="fa-solid fa-pen"></i> Taslak</span>');
    $('#pv-btn').css({ background: color, borderColor: color });
  }

  $('#examForm').on('input change', 'input, select, textarea', render);
  render();
})(jQuery);
