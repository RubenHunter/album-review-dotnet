const table = document.querySelector(".table");
const refreshButton = document.querySelector("#refreshButton");
const apiUrl = "/Api/Publishers";

function fetchAndDisplayRecords() {
    fetch(apiUrl, {
        method: 'GET',
        headers: {
            'Accept': 'application/json'
        }
    })
        .then(function (response) {
            if (response.ok) {
                return response.json();
            } else {
                throw new Error(`HTTP error! Status: ${response.status}`);
            }
        })
        .then(function (data) {
            while (table.rows.length > 1) {
                table.deleteRow(1);
            }
            data.forEach(publisher => {
                const row = table.insertRow();
                const nameCell = row.insertCell(0);
                const marketValueCell = row.insertCell(1);
                const ceonameCell = row.insertCell(2);
                const yearfounderCell = row.insertCell(3);
                const adressCell = row.insertCell(4);
                const numberofemployeesCell = row.insertCell(5);
                const countryCell = row.insertCell(6);
                

                nameCell.textContent = publisher.name;
                marketValueCell.textContent = publisher.marketValue;
                ceonameCell.textContent = publisher.ceoName;
                yearfounderCell.textContent = publisher.yearFounded;
                adressCell.textContent = publisher.registeredAddress;
                numberofemployeesCell.textContent = publisher.numberOfEmployees;
                countryCell.textContent = publisher.country;
            });
        })
        .catch(function (error) {
            console.error("Failed to fetch publishers:", error);
        });
}

refreshButton.addEventListener("click", fetchAndDisplayRecords);
window.addEventListener("load", fetchAndDisplayRecords);