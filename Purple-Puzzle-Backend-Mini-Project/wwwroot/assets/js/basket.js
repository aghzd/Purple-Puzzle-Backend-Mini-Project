"use strict";

$(document).ready(function () {


    //add product to basket
    let basketAddBtns = document.querySelectorAll(".basket-add-btn");

    basketAddBtns.forEach(btn => {
        btn.addEventListener("click", function () {
            let id = parseInt(this.getAttribute("data-id"));
            fetch(`/Home/AddProductToBasket/${id}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                }
            })
                .then(response => {
                    return response.json();
                }).then(data => {
                    document.querySelector(".rounded-circle").innerText = data.count
                    document.querySelector(".total-price-home").innerText = `CART ₼ ${data.total}`
                })
        });
    });



    //Delete Basket item

    let deleteBasketBtns = document.querySelectorAll(".delete-basket-btn");

    deleteBasketBtns.forEach(btn => {
        btn.addEventListener("click", function () {
            let id = parseInt(this.getAttribute("data-id"));
            fetch(`/basket/delete/${id}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                }
            })
                .then(response => {
                    if (response.ok) {
                        const row = btn.closest("tr");
                        row.remove();

                        location.reload(); 
                    } else {
                        alert("Silinmə zamanı xəta baş verdi.");
                    }
                });
        });
    });


})