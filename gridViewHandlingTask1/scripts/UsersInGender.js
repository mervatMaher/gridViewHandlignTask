
window.addEventListener('DOMContentLoaded', () => {
    const sApiUrl = `${sApisUrl}/Gender/arrlUsersGender`;

    fetch(sApiUrl)
        .then(jResponse => jResponse.json())
        .then(oData => {

            console.log("API Response:", oData);

            const nMaleCount = oData.Male;
            const nFemaleCount = oData.Female;

            console.log("Male:", nMaleCount, "Female:", nFemaleCount);


            const cGenderCh = document.getElementById("cGenderChart");
            new Chart(cGenderCh, {
                type: 'doughnut',
                data: {
                    labels: [sMale, sFemale],
                    datasets: [{
                        label: sGenderChartTitle,
                        data: [nMaleCount, nFemaleCount],
                        backgroundColor: ['#36A2EB', '#FF6384'],
                        borderWidth: 1
                    }],
                },
                options: {
                    responsive: true,
                    plugins: {
                        legend: {
                            position: 'top',
                        },
                        title: {
                            display: true,
                            text: sGenderChartTitle
                        }
                    }
                }
            });
        }).catch(error => {
            console.error('Error fetching gender data:', error);
        });

});

