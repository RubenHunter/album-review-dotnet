document.addEventListener("DOMContentLoaded", function () {
    const updateButton = document.getElementById("updateRatingBtn");

    if (updateButton) {
        updateButton.addEventListener("click", async function () {
            const reviewId = document.getElementById("reviewId")?.value || updateButton.getAttribute("data-review-id");
            const newRating = document.getElementById("ratingInput").value;
            console.log("Review ID:", reviewId);
            console.log("New Rating:", newRating);
            
            if (!reviewId) {
                console.error("Review ID missing!");
                alert("Review ID missing!");
                return;
            }

            if (! newRating || isNaN( newRating) || parseFloat( newRating) <= 0) {
                console.error("Invalid rating!");
                alert("Invalid rating!");
                return;
            }

            try {
                const response = await fetch(`/api/reviews/${reviewId}`, {
                    method: "PUT",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify({ rating: parseFloat( newRating) })
                });
                const data = await response.json();

                if (response.ok) {
                    document.getElementById("updateMessage").textContent = "Rating edited successfully!";
                    document.getElementById("updateMessage").style.color = "green";
                } else {
                    console.error("Error with updating Rating:", data);
                    document.getElementById("updateMessage").textContent = "Failed: " + (data.message || response.status);
                    document.getElementById("updateMessage").style.color = "red";
                }
            } catch (error) {
                console.error("Request failed:", error);
                alert("There was an error with the communication with the server.");
            }
        });
    }
});
