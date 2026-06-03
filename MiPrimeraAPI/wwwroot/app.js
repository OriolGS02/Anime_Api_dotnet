console.log("NEW VERSION LOADED");
// ===========================
// ANIMES
// ===========================
const animesUrl = "/api/Anime"
const animesDetailsUrl = "/api/Anime/Details"
const studiosUrl = "/api/AnimationStudio"
const studiosAnimeUrl = "/api/AnimationStudio/Anime"
const reviewsByReviewer = ""
const reviwers=""



async function loadAnimes()
{
    const response = await fetch(animesUrl)

    const animes = await response.json()

    const list = document.getElementById("animeList");

    list.innerHTML = "";

    
    for (const anime of animes)
    {
        const animedetails = await fetch(`${animesDetailsUrl}/${anime.id}`)

        const details = await animedetails.json()

        
        const li = document.createElement("li");
        li.textContent = anime.name;

        const sublist = document.createElement("ul");
        li.appendChild(sublist)

        const li2 = document.createElement("li");
        li2.textContent = details.studioName;

        sublist.appendChild(li2);

        list.appendChild(li);
                
        
    }

   

    
}

loadAnimes();


const AnimeButton = document.getElementById("animesButton")
AnimeButton.addEventListener("click", AnimeList);

async function AnimeList() {
    console.log("button clicked");

    const response = await fetch(animesUrl)

    const animes = await response.json()

    const testList = document.getElementById("testLists");

    testList.innerHTML = "";


    for (const anime of animes) {

        const li = document.createElement("li");
        li.textContent = anime.name;

        testList.appendChild(li);
    }
}

const StudioButton = document.getElementById("studiosButton")
StudioButton.addEventListener("click", StudiosList);
async function StudiosList() {
    console.log("button clicked");

    const response = await fetch(studiosUrl)

    const studios = await response.json()

    const testList = document.getElementById("testLists");

    testList.innerHTML = "";


    for (const studio of studios) {

        const li = document.createElement("li");
        li.textContent = studio.name;

        testList.appendChild(li);
    }
}
