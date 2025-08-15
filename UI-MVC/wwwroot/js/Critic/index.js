const criticId = document.getElementById('criticId').value;
console.log('Critic ID:', criticId);

async function loadCriticReviews(){
    try{
        const response = await fetch(`/api/critics/${criticId}/reviews`);
        if (response.status === 204) {
            document.getElementById('reviewsTableBody').innerHTML = '<tr><td colspan="7">No reviews found</td></tr>';
            return;
        }
        const reviews = await response.json();
        const tableBody = document.getElementById('reviewsTableBody');
        tableBody.innerHTML = '';
        
        reviews.forEach(review => {
            tableBody.innerHTML += `
            <tr>
                <td>${review.title || "N/A"}</td>
                <td>${review.rating || "N/A"}</td>
                <td>${review.platform || "N/A"}</td>
                <td>${review.publishingDate || "N/A"}</td>
            </tr>`
        });
    } catch (e) {
        console.log('Error: ',e)
    }
}

async function loadReviewOptions() {
    try {
        const response = await fetch('/api/critics');
        if (response.status === 204) {
            document.getElementById('reviewSelect').innerHTML = '<option value="">No reviews available</option>';
            return;
        }
        const reviews = await response.json();
        const select = document.getElementById('reviewSelect');
        select.innerHTML = '<option value="">Choose a review...</option>';
        reviews.forEach(review => {
            select.innerHTML += `<option value="${review.id}">${review.title || "N/A"}</option>`;
        });
    } catch (error) {
        console.error('Error:', error);
    }
}

window.addEventListener("load", loadReviewOptions(), loadCriticReviews());

document.addEventListener("DOMContentLoaded", function () {
    const addReviewForm = document.getElementById("addReviewForm");
    addReviewForm.addEventListener("submit", handleAddReview);

    function handleAddReview(e) {
        e.preventDefault();
        const reviewId = document.getElementById("reviewSelect").value;
        const comment = document.getElementById("comment").value;
        console.log('Review ID:', reviewId, 'Comment:', comment);

        fetch(`/api/critics/${criticId}/reviews`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({ 
                reviewId: reviewId,
                comment: comment
            })
        })
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {
            console.log('Review added successfully:', data);
            loadCriticReviews();
        })
        .catch(error => console.error('Error adding review:', error));
    }
});