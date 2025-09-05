const sApiUrl = `${sApisUrl}/Language/arrlUsersLanguages`;
fetch(sApiUrl)
    .then(jResponse => jResponse.json())
    .then(oData => {
        console.log("API Response:", oData);

        const languageTranslations = {
            "Arabic": sArabicLang,
            "English": sEnglishLang,
            "Math": sMathLang
        };

        const isRTL = document.documentElement.dir === 'rtl';

        const sLanguageNames = oData.map(item => {
            const original = item.sLanguageName;
            return languageTranslations[original] || original;
        });
        const nUsersCount = oData.map(item => item.nUserCounts);

        console.log("Client Names:", sLanguageNames);
        console.log("Language Counts:", nUsersCount);

        if (isRTL) {
            sLanguageNames.reverse();  
            nUsersCount.reverse();     
        }

        const charElement = document.getElementById("userLanguageChart");
   

        new Chart(charElement, {
            type: 'bar',
            data: {
                labels: sLanguageNames,
                datasets: [{
                    label: sLanguageChartTitle,
                    data: nUsersCount,
                    backgroundColor: ['#36A2EB', '#FF6384'],
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true, 
                plugins: {
                    legend: {
                        position: 'top',
                        labels: {
                            textAlign: isRTL ? 'right' : 'left'
                        }
                    },
                    title: {
                        display: true,
                        text: sUserLanguage,
                        align: isRTL ? 'end' : 'start',
                        rtl: isRTL
                    },
                    tooltip: {
                        rtl: isRTL,
                        bodyAlign: isRTL ? 'right' : 'left',
                        titleAlign: isRTL ? 'right' : 'left'
                    }
                },
                layout: {
                    padding: {
                        right: isRTL ? 10 : 0,
                        left: isRTL ? 0 : 10
                    }
                },
                scales: {
                    x: {
                        position: 'bottom',
                        ticks: {
                            align: isRTL ? 'end' : 'start'
                        },
                        grid: {
                            drawTicks: true
                        }
                    },
                    y: {
                        position: isRTL ? 'right' : 'left', 
                        reverse: false, 
                        ticks: {
                            align: isRTL ? 'start' : 'end'
                        },
                        grid: {
                            drawTicks: true
                        }
                    }
                }
            }
                    
            
        });
    })
    .catch(error => {
        console.error('Error fetching language data:', error);
    });