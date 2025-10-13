"use-strict";


//deleteo ourPartnerBtn
let deleteOurPartnerBtns = document.querySelectorAll(".delete-ourpartner-btn");

deleteOurPartnerBtns.forEach(btn => {
    btn.addEventListener("click", function () {
        let id = parseInt(this.getAttribute("data-id"));
        fetch(`/admin/ourpartner/delete/${id}`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            }
        })
            .then(response => {
                if (response.ok) {
                    btn.parentNode.parentNode.remove();
                    console.log("deleted");
                }
                else {
                    alert("Delete failed.");
                }
            })
    });
});