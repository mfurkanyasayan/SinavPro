/* SınavPro - Ortak Admin JS (toast, AJAX silme, AJAX yayın anahtarı) */
(function ($) {
  'use strict';

  function token() { return $('#af input[name="__RequestVerificationToken"]').val(); }

  // Notyf (AspNetCoreHero) örneği varsa onu, yoksa SweetAlert2 toast kullanır
  window.toast = function (type, message) {
    try {
      if (window.notyf && typeof window.notyf[type] === 'function') { window.notyf[type](message); return; }
      if (window.notyf && typeof window.notyf.open === 'function') { window.notyf.open({ type: type, message: message }); return; }
    } catch (e) { /* fallback */ }
    Swal.fire({ toast: true, position: 'top-end', icon: type === 'error' ? 'error' : 'success', title: message, showConfirmButton: false, timer: 3000, timerProgressBar: true });
  };

  function esc(s) { return $('<div>').text(s == null ? '' : s).html(); }

  function checkEmpty($tbody) {
    if ($tbody.find('tr:not(.empty-row)').length === 0 && $tbody.find('.empty-row').length === 0) {
      var cols = $tbody.closest('table').find('thead th').length;
      $tbody.append('<tr class="empty-row"><td colspan="' + cols + '"><div class="empty-state"><i class="fa-regular fa-folder-open"></i>Kayıt bulunamadı.</div></td></tr>');
    }
  }

  // ---------- AJAX: SweetAlert2 onaylı silme ----------
  $(document).on('click', '.js-delete', function () {
    var $btn = $(this);
    var url = $btn.data('url');
    var id = $btn.data('id');
    var name = $btn.data('name') || 'Bu kayıt';
    var warning = $btn.data('warning') || '';

    Swal.fire({
      title: 'Emin misiniz?',
      html: '<b>' + esc(name) + '</b> kalıcı olarak silinecek.' + (warning ? '<div class="mt-2 small text-danger">' + esc(warning) + '</div>' : ''),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: '<i class="fa-solid fa-trash me-1"></i> Evet, sil',
      cancelButtonText: 'Vazgeç',
      confirmButtonColor: '#ef4444',
      reverseButtons: true,
      focusCancel: true
    }).then(function (result) {
      if (!result.isConfirmed) return;

      $btn.prop('disabled', true);
      $.ajax({ url: url, type: 'POST', data: { id: id }, headers: { 'RequestVerificationToken': token() } })
        .done(function (res) {
          if (res && res.success) {
            var $row = $btn.closest('tr');
            var $tbody = $row.closest('tbody');
            $row.css('background', '#fee2e2').find('td').animate({ opacity: 0 }, 250);
            $row.fadeOut(350, function () { $(this).remove(); checkEmpty($tbody); });
            toast('success', res.message);
          } else {
            $btn.prop('disabled', false);
            toast('error', (res && res.message) || 'Silme işlemi başarısız.');
          }
        })
        .fail(function () { $btn.prop('disabled', false); toast('error', 'İşlem sırasında bir hata oluştu.'); });
    });
  });

  // ---------- AJAX: Yayına Al / Pasife Al ----------
  $(document).on('change', '.js-toggle-publish', function () {
    var el = this, $sw = $(this), want = el.checked;
    $sw.prop('disabled', true);

    $.ajax({ url: $sw.data('url'), type: 'POST', data: { id: $sw.data('id') }, headers: { 'RequestVerificationToken': token() } })
      .done(function (res) {
        if (res && res.success) {
          el.checked = res.isPublished;
          $sw.closest('tr').find('.pub-label')
            .text(res.isPublished ? 'Yayında' : 'Taslak')
            .toggleClass('text-success', res.isPublished).toggleClass('text-muted', !res.isPublished);
          toast('success', res.message);
        } else {
          el.checked = !want;
          toast('error', (res && res.message) || 'Durum değiştirilemedi.');
        }
      })
      .fail(function () { el.checked = !want; toast('error', 'İşlem sırasında bir hata oluştu.'); })
      .always(function () { $sw.prop('disabled', false); });
  });

  // ---------- Mobil sidebar ----------
  $('#sidebarToggle').on('click', function () { $('#spSidebar').toggleClass('open'); });
  $(document).on('click', function (e) {
    if ($(window).width() < 992 && !$(e.target).closest('#spSidebar, #sidebarToggle').length) $('#spSidebar').removeClass('open');
  });
})(jQuery);
