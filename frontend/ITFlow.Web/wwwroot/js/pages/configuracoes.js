document.addEventListener("DOMContentLoaded", function () {

    const buttons =
        document.querySelectorAll("[data-settings-target]");

    const sections =
        document.querySelectorAll("[data-settings-section]");

    buttons.forEach(function (button) {

        button.addEventListener("click", function () {

            const target =
                button.getAttribute("data-settings-target");

            buttons.forEach(function (item) {
                item.classList.remove("active");
            });

            sections.forEach(function (section) {
                section.classList.remove("active");
            });

            button.classList.add("active");

            const selectedSection =
                document.querySelector(
                    `[data-settings-section="${target}"]`
                );

            if (selectedSection) {
                selectedSection.classList.add("active");
            }

        });

    });

});
