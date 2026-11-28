/* Soru Ekle/Düzenle - doğru cevap kartları + görsel önizleme */
(function ($) {
  function setCorrect(opt) {
    $('.opt-card').removeClass('correct');
    $('.opt-card[data-opt="' + opt + '"]').addClass('correct');
    $('#co-' + opt).prop('checked', true);
  }

  $(document).on('click', '.opt-card .pick, .opt-card .letter', function () {
    setCorrect($(this).closest('.opt-card').data('opt'));
  });

  var current = $('input[name="CorrectOption"]:checked').val() || 'A';
  setCorrect(current);

  $('#ImageFile').on('change', function () {
    var f = this.files && this.files[0];
    if (!f) { $('#newImgWrap').addClass('d-none'); return; }
    var reader = new FileReader();
    reader.onload = function (e) { $('#newImg').attr('src', e.target.result); $('#newImgWrap').removeClass('d-none'); };
    reader.readAsDataURL(f);
  });
})(jQuery);
