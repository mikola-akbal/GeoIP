/* 
 * Использование Web сервиса IPStack через браузер
 * GeoIP должна быть запущена - этот скрипт работает в связке с GeoIP.
 * Скрипт запрашивает у GeoIP адрес, сведения о котором нужно загрузить,
 * загружает с помощью веб-формы, и отсылает результат GeoIP
 * 
 * Как инжектировать скрипт на страницу https://ipstack.com/ :
 * 
 * 1) Открываешь страницу https://ipstack.com/
 * 2) Открываешь в ней консоль
 * 3) Вставляешь и выполняешь ниженаписанный код:




var script = document.createElement('script');
script.src = 'https://localhost:44339/js/ipstack.js';
script.type = 'text/javascript';
document.getElementsByTagName('head')[0].appendChild(script);




 * 
 * 
*/




function GeoIPAction() {
	return new Promise((resolve, reject) => {
		var GetHttpRequest = new XMLHttpRequest();

		GetHttpRequest.onreadystatechange = function () {
			if (this.readyState == 4) {
				if (this.status == 200) {
					var Address = GetHttpRequest.responseText;

					// Если GeoIP не прислала адрес
					if (Address == null || Address == undefined || Address == "") {
						resolve();
					}

					var PreviousDiv = $("div.i_body").html();

					$("input[name='iptocheck']").val(Address);
					$("#ipcheck_submit").click();

					var TimerVariable = setInterval(function () {
						/* Rate limit reached. Try again later. :(
						 * 
						 * 40 адресов позволил взять, после этого перестал выдавать.
						 * Правда, перед этим пробовал впустую другие.
						 * 
						 * Получилось 100 за раз.
						 * 
						 * <div class="i_body error rate_limit_exceeded"></div>
						*/
						var DivRateLimitExceeded = $("div.rate_limit_exceeded").html();
						if (DivRateLimitExceeded != undefined) {
							console.log("Превышена разрешённая частота запросов");
							clearInterval(TimerVariable);
							reject("exit");
							return;
						}

						var CurrentDiv = $("div.i_body").html();

						/* Чтобы предотвратить использование div,
						 * который находицца в процессе изменений
						 * 
						 * Если текущий div такой же, как и 200 мс назад -
						 * изменения устоявшиеся - либо ещё не произошли,
						 * либо уже закончились
						*/
						if (CurrentDiv != PreviousDiv) {
							PreviousDiv = CurrentDiv;
							return;
						}

						var DataObjectIPIndex = CurrentDiv.indexOf('data-object="ip"');
						if (DataObjectIPIndex < 0) {
							return;
						}

						var CloseDivIndex = CurrentDiv.indexOf("</div>", DataObjectIPIndex);
						if (CloseDivIndex < 0) {
							return;
						}

						/* substring - между двумя индексами, не включая последний
						 * substr - стартовый индекс и количество
						*/
						var Portion = CurrentDiv.substring(DataObjectIPIndex, CloseDivIndex);

						var AddressIndex = Portion.indexOf(Address);
						if (AddressIndex < 0) {
							return;
						}

						clearInterval(TimerVariable);

						console.log("Получены сведения для адреса: " + Address);

						var SendHttpRequest = new XMLHttpRequest();

						SendHttpRequest.open("POST", "https://localhost:44339/IPStack/WebDataIPv4", true);
						SendHttpRequest.setRequestHeader("Content-type", "application/x-www-form-urlencoded");
						SendHttpRequest.send("Data=" + encodeURIComponent(CurrentDiv));

						resolve();
					}, 200 /* timeout, ms */ );
				}
				else {
					console.log("Ошибка при получении ответа от GeoIP. statusText = " + this.statusText);
					reject();
				}
			}
		};

		GetHttpRequest.open("GET", "https://localhost:44339/IPStack/GetRandomIPv4NotRetrieved", true);
		GetHttpRequest.send();
	});
}

function CallGeoIPAction() {
	const promise = GeoIPAction();
	promise.then(CallGeoIPAction, function (parameter) {
		if (parameter == "exit") {
			console.log("Завершение скрипта");
			return;
		}

		setTimeout(CallGeoIPAction, 60 * 1000);
	});
}

CallGeoIPAction();
