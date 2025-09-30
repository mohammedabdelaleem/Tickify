function confirmDelete(itemId, controller, removeCallback, successText = "Item has been deleted.") {
    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: `/Admin/${controller}/Delete`,
                type: "POST",
                data: {
                    __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val(),
                    id: itemId
                },
                success: function (response) {
                    if (response.success) {
                        toastr.success(response.message);

                        // run custom DOM removal logic
                        if (removeCallback) removeCallback(itemId);

                        Swal.fire("Deleted!", successText, "success");
                    } else {
                        toastr.error("Error: " + response.message);
                    }
                },
                error: function (xhr, status, error) {
                    toastr.error("Something went wrong " + error);
                }
            });
        }
    });
}

// Table version (Actor, Producer, etc.)
function deleteItem(itemId, controller) {
    confirmDelete(itemId, controller,
        id => $(`tr[data-id='${id}']`).remove(),
        "Your item has been deleted."
    );

}


// Card/Grid version (Cinemas)
function deleteItem2(itemId, controller) {
    confirmDelete(itemId, controller,
        id => $(`button[data-id='${id}']`).closest(".col-12").remove(),
        "Cinema has been deleted."
    );
}

// ✅ Movie version
function deleteMovie(movieId) {
    confirmDelete(movieId, "Movie",
        id => $(`[data-id='${id}']`).remove(),
        "Movie has been deleted."
    );
}
