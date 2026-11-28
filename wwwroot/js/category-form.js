/* Kategori Ekle/Düzenle - renk paleti, ikon seçici, canlı önizleme */
(function ($) {
  function normColor(v) { return /^#[0-9a-fA-F]{6}$/.test(v || '') ? v : '#4e73df'; }

  function render() {
    var color = normColor($('#ColorCode').val());
    var icon = $('#IconClass').val() || 'fas fa-folder';
    $('#pv-bar').css('background', color);
    $('#pv-ico').css({ background: color + '22', color: color }).html('<i class="' + icon + '"></i>');
    $('#pv-name').text($('#Name').val() || 'Kategori Adı');
    $('#pv-desc').text($('#Description').val() || 'Kategori açıklaması burada görünecek...');
    $('#customColor').val(color);
    $('.swatch').removeClass('selected').filter(function () { return ($(this).data('color') + '').toLowerCase() === color.toLowerCase(); }).addClass('selected');
    $('.icon-opt').removeClass('selected').filter(function () { return $(this).data('icon') === icon; }).addClass('selected');
  }

  $(document).on('click', '.swatch', function () { $('#ColorCode').val($(this).data('color')); render(); });
  $(document).on('click', '.icon-opt', function () { $('#IconClass').val($(this).data('icon')); render(); });
  $('#customColor').on('input', function () { $('#ColorCode').val(this.value); render(); });
  $('#catForm').on('input change', 'input, textarea', render);
  render();
})(jQuery);
