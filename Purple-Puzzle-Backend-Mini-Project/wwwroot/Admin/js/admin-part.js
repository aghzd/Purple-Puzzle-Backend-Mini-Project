"use strict";


//Delete Slider

let deleteSliderBtns = document.querySelectorAll(".delete-slider-btn");

deleteSliderBtns.forEach(btn => {
    btn.addEventListener("click", function () {
        let id = parseInt(this.getAttribute("data-id"));
        fetch(`/admin/slider/delete/${id}`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            }
        })
            .then(response => {
                if (response.ok) {
                    btn.parentNode.parentNode.remove();
                }
                else {
                    alert("Delete failed.");
                }
            })
    });
});



