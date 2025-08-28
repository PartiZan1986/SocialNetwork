// Необходимо для страницы регистрации
function populateDays() {
    var ddlMonth = document.getElementById("ddlMonth");
    var ddlYear = document.getElementById("ddlYear");
    var ddlDay = document.getElementById("ddlDay");

    var selectedMonth = ddlMonth.value ? parseInt(ddlMonth.value) : null;
    var selectedYear = ddlYear.value ? parseInt(ddlYear.value) : null;

    // Очищаем список дней
    ddlDay.innerHTML = '<option value="">День</option>';

    if (selectedMonth && selectedYear) {
        // Получаем количество дней в выбранном месяце и году
        var daysInMonth = new Date(selectedYear, selectedMonth, 0).getDate();

        // Заполняем дни
        for (var i = 1; i <= daysInMonth; i++) {
            var option = document.createElement("option");
            option.value = i;
            option.text = i;
            ddlDay.appendChild(option);
        }
    }
}
