import React, {useEffect, useState} from "react";


function ScorePage({onLogout}) {
    const [totalPoints, setTotalPoints] = useState("");
    const [bonusTitle, setBonusTitle] = useState("");
    const [currentUser, setCurrentUser] = useState("");
    const [completedTasks, setComplitedTask] = useState("");
    const [streakTitle, setStreakTitle] = useState([]);
    const [streakDays, setStreakDays] = useState(0);



    const token = localStorage.getItem("token");

    const achievements = [
        {title: "Πρώτα Βήματα", tasks:1},
        {title: "Παραγωγικός", tasks:10},
        {title: "ToDo Master", tasks:50},
    ]
     const streakAchievements = [
        {title: "Δύο Μέρες", days:2},
        {title: "Εβδομάδα", days:7},
    ]

    useEffect(() =>{
        const runCalculation = async () => {
            try{
                const response = await fetch(`http://localhost:5244/api/stats/call-api-tasks`, {
                    method: "GET",
                    headers: {
                        "Authorization": `Bearer ${token}`
                    }
                });
                const data = await response.json();
                console.log("User Data:", data);

                
                
                setCurrentUser(data.user || []);
                setStreakDays(data.maxStreaks || 0);

            }
            catch(error){
                console.error("Error in calculation:", error);
            }
        };
        runCalculation();
}, []);

const nextAchievements = achievements.find(a=>a.tasks > completedTasks);
const currentAchievement = [...achievements].reverse().find(a=> completedTasks >= a.tasks);

let progress = 0;
if(nextAchievements){
    const prevTasks = currentAchievement ? currentAchievement.tasks : 0;
    progress = ((completedTasks - prevTasks) / (nextAchievements.tasks - prevTasks)) *100;
}
else{
    progress = 100;
}

const nextStreak = streakAchievements.find(a=>a.days > streakDays);
const currentStreak = [...streakAchievements].reverse().find(a=> streakDays >= a.days);

let progressStreak = 0;
if(nextStreak){
    const prevDays = currentStreak ? currentStreak.days : 0;
    progressStreak = ((streakDays - prevDays) / (nextStreak.days - prevDays)) * 100;
}
else{
    progressStreak = 100;
}

useEffect(() => {
    const fetchUserDeatils = async () => {
        try{
            const response = await fetch(`http://localhost:5244/api/stats/get-tasks`, {
                method: "GET",
                headers: {
                    "Authorization": `Bearer ${token}`
                }
            });
            const data = await response.json();
            console.log("User Tasks Details:", data);

            setComplitedTask(data.completedTasks || []);

            console.log("Tasks:", data.completedTasks);
            setTotalPoints(data.totalPoints || []);

            setBonusTitle(data.achievementsBouns?.title || "");

            console.log("Here:", data.achievementsBouns?.title || "");
            const titles = data.multiStreaksAchievements?.filter(x=>x.isActive == true).flatMap(x=>x.streakAchievements.map(sa=>sa.title)) || [];

            console.log(titles);
            setStreakTitle(titles.join(", "));
            

        }
        catch(error){
            console.error("Error in fetch data about tasks:", error);
        }
    };
    fetchUserDeatils();
}, []);

const handleLogout = () => {
        localStorage.removeItem("token");
        onLogout();

    }


    return(
        <div className="bg-white shadow-lg rounded-3xl p-16">
            <div className="flex justify-between items-center mb-6">
                <h1 className="text-3xl font-bold text-center text-black-800">Welcome {currentUser.name}, </h1>
                <button onClick={handleLogout} className="bg-red-600 text-white px-4 py-2 rounded-lg hover:bg-red-700 transition-colors">Logout</button>
            </div>
                <h2 className="text-2xl font-bold text-center text-gray-800 mb-6">Complited Tasks: {completedTasks} & Points: {totalPoints}</h2>
                <h2 className="text-2xl font-bold text-center text-gray-800 mb-6"> Streaks Title: {streakTitle}</h2>
                <h2 className="text-2xl font-bold text-center text-gray-800 mb-6"> Bonus Title: {bonusTitle ?? "No Bonus Achievement"}</h2>

                <div className="mt-8">
                    <h3 className="text-xl font-semibold text-gray-700 mb-2">
                        Πρόοδος προς το επόμενο achievement
                    </h3>
                    {nextAchievements ? (
                        <>
                            <div className="w-full bg-gray-200 rounded-full h-6">
                                <div className="bg-blue-500 h-6 rounded-full text-right pr-2 text-white font-bold" style={{width: `${progress}%`}}>
                                    {Math.floor(progress)}%
                                </div>
                            </div>
                            <p className="text-sm text-gray-600 mt-2">
                                {completedTasks} / {nextAchievements.tasks} tasks
                            </p>
                            <p className="text-sm font-medium text-gray-800 mt-1">
                                Επόμενο Achievement: <b>{nextAchievements.title}</b>
                            </p>
                        </>) :(
                            <p className="text-green-600 font-bold">Έχεις ολοκληρώσει όλα τα achievements!</p>
                    )}
                </div>

                <div className="mt-8">
                    <h3 className="text-xl font-semibold text-gray-700 mb-2">
                        Πρόοδος προς το επόμενο achievement (streak)
                    </h3>
                    {nextStreak ? (
                        <>
                            <div className="w-full bg-gray-200 rounded-full h-6">
                                <div className="bg-blue-500 h-6 rounded-full text-right pr-2 text-white font-bold" style={{width: `${progressStreak}%`}}>
                                    {Math.floor(progressStreak)}%
                                </div>
                            </div>
                            <p className="text-sm text-gray-600 mt-2">
                                {streakDays} / {nextStreak.days} μέρες
                            </p>
                            <p className="text-sm font-medium text-gray-800 mt-1">
                                Επόμενο Achievement: <b>{nextStreak.title}</b>
                            </p>
                        </>) :(
                            <p className="text-green-600 font-bold">Έχεις ολοκληρώσει όλα τα streak achievements!</p>
                    )}
                </div>

        </div>
    );
}

export default ScorePage;