"use strict";


//Delete Work

let deleteWorkBtns = document.querySelectorAll(".delete-work-btn");

deleteWorkBtns.forEach(btn => {
    btn.addEventListener("click", function () {
        let id = parseInt(this.getAttribute("data-id"));
        fetch(`/admin/workadmin/delete/${id}`, {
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
