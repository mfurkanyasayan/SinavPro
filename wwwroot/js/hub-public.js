/* Öğrenci arayüzü: hub'a sessizce bağlanır (admin panelindeki çevrimiçi sayacı için). */
(function () {
  'use strict';
  if (typeof signalR === 'undefined') return;
  var connection = new signalR.HubConnectionBuilder()
    .withUrl('/general-hub')
    .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
    .build();
  connection.start().catch(function () { /* sessiz geç */ });
})();
