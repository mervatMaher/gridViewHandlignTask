function PreviewImage(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            var image = document.getElementById("imgUserImage");
            image.src = e.target.result;
            image.style.display = "block";
            image.style.width = "100px";
            image.style.height = "100px";
        }

        reader.readAsDataURL(input.files[0]);
    }
}

function PreviewImageInCustomerUserPage(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            var image = document.getElementById("imgUserImagePreview");
            image.src = e.target.result;
            image.style.display = "block";
        }

        reader.readAsDataURL(input.files[0]);
    }
}
