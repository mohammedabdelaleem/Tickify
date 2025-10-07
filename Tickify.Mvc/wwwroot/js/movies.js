

    document.addEventListener("DOMContentLoaded", function () {
    const modal = document.getElementById("classModal");
    if (!modal) return;

    // When modal opens, capture the movie ID
    modal.addEventListener("show.bs.modal", function (event) {
        const button = event.relatedTarget;
    const movieId = button?.getAttribute("data-movieid");
    const hiddenInput = document.getElementById("selectedMovieId");
    if (hiddenInput) hiddenInput.value = movieId;
    });

    // When Confirm is clicked
    const confirmBtn = document.getElementById("confirmBooking");
    confirmBtn?.addEventListener("click", function () {
        const movieId = document.getElementById("selectedMovieId")?.value;
    const benchClass = document.getElementById("benchClass")?.value;

    if (!movieId) {
        alert("No movie selected.");
    return;
        }

    console.log(`Redirecting: movieId=${movieId}, benchClass=${benchClass}`);
    window.location.href = `/Order/AddToCart?movieId=${movieId}&benchClass=${benchClass}`;
    });
});


