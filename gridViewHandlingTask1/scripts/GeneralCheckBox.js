function toggleSelectAll(masterCheckBox) {

    var grid = masterCheckBox.closest('table');
    var checkBoxes = grid.querySelectorAll('.cbChild input[type="checkbox"]');
    for (var i = 0; i < checkBoxes.length; i++) {
        checkBoxes[i].checked = masterCheckBox.checked
    }

}

function updateSelectAll(childCheckBox) {
    grid = childCheckBox.closest('table');
    var checkBoxes = grid.querySelectorAll('.cbChild input[type="checkbox"]');
    var masterCheckBox = grid.querySelector('input[id$="cbSelectAll"]');

    if (!masterCheckBox) return;

    var allChecked = true;
    for (var i = 0; i < checkBoxes.length; i++) {
        if (!checkBoxes[i].checked) {
            allChecked = false;
            break;
        }
    }

    masterCheckBox.checked = allChecked;
}

// show confirmation modal
function SearchForDeleteUsers() {
    var cbCheckboxes = document.querySelectorAll(".cbChild input[type='checkbox']");
    var bSelected = false;

    cbCheckboxes.forEach(function (cb) {
        if (cb.checked) {
            document.getElementById("lblNoUsersMessage").style.display = "none";
            var row = cb.closest("tr");
            var hiddenField = row ? row.querySelector("input[type='hidden']") : null;

            if (hiddenField && hiddenField.value.trim() !== "") {
                bSelected = true;
            }
        }
    });

    if (bSelected) {
        showDeleteModal();
        //document.getElementById('DeleteModal').style.display = "block";

    } else {
        document.getElementById("lblNoUsersMessage").style.display = "block";
        return false;
    }

}

function showDeleteModal() {
    document.getElementById('DeleteModal').style.display = 'block';
}

function closeModal() {
    document.getElementById('DeleteModal').style.display = 'none';
}

// single delete
function getClientIdFromRow(LinkButtonElement) {
    var row = LinkButtonElement.closest("tr");
    var clientId = row.getAttribute("clientId");
    if (clientId != null) {
        document.getElementById("hdnSelectedClientId").value = clientId;

        showDeleteModalSingleUser();
    } else {
        document.getElementById("lblNoDeleteMessage").style.display = "block";
        
    }

    return false;

}


function showDeleteModalSingleUser() {
    document.getElementById('DeleteModalSingleUser').style.display = 'block';
}


function closeModalSingleUser() {
    document.getElementById('DeleteModalSingleUser').style.display = 'none';
}

