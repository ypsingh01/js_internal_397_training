document.getElementById("regForm").addEventListener("submit", submitForm);

function submitForm(event)
{
    event.preventDefault();

    let name = document.getElementById("name").value.trim();
    let email = document.getElementById("email").value.trim();
    let course = document.getElementById("course").value;
    let terms = document.getElementById("terms").checked;

    let genderList = document.getElementsByName("gender");
    let gender = "";

    for (let i = 0; i < genderList.length; i++)
    {
        if (genderList[i].checked)
        {
            gender = genderList[i].value;
        }
    }

    if (name === "")
    {
        alert("Name should not be empty");
        return;
    }

    if (email === "" || !email.includes("@") || !email.includes("."))
    {
        alert("Please enter a valid email");
        return;
    }

    if (gender === "")
    {
        alert("Please select gender");
        return;
    }

    if (course === "")
    {
        alert("Please select course");
        return;
    }

    if (!terms)
    {
        alert("Please accept terms & conditions");
        return;
    }

    document.getElementById("output").innerHTML =
        "<p class='success'>Registration Successful!</p>" +
        "<p>Name: " + name + "</p>" +
        "<p>Email: " + email + "</p>" +
        "<p>Gender: " + gender + "</p>" +
        "<p>Course: " + course + "</p>";
}
