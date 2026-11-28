/* Soru Bankası - AJAX canlı arama + hızlı önizleme modalı */
(function ($) {
  var $wrap = $('#qWrap');
  var timer;

  function load() {
    $('#qBody').addClass('loading');
    $.get($wrap.data('search-url'), { q: $('#qSearch').val(), examId: $('#qExam').val() })
      .done(function (html, status, xhr) {
        $('#qBody').html(html).removeClass('loading');
        $('#qCount').text(xhr.getResponseHeader('X-Total-Count') || '0');
      })
      .fail(function () { $('#qBody').removeClass('loading'); toast('error', 'Arama sırasında bir hata oluştu.'); });
  }

  $('#qSearch').on('input', function () { clearTimeout(timer); timer = setTimeout(load, 250); });
  $('#qExam').on('change', load);

  $(document).on('click', '.js-preview', function () {
    var id = $(this).data('id');
    $('#previewBody').html('<div class="text-center py-5 text-muted"><i class="fa-solid fa-spinner fa-spin fa-lg"></i></div>');
    bootstrap.Modal.getOrCreateInstance(document.getElementById('previewModal')).show();
    $('#previewBody').load($wrap.data('preview-url') + '?id=' + id, function (resp, status) {
      if (status === 'error') $('#previewBody').html('<div class="text-danger">Soru yüklenemedi.</div>');
    });
  });
})(jQuery);
