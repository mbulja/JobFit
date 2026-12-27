const COLUMNS = [
    { status: "Saved", color: "#8a8577" },
    { status: "Applied", color: "#2f6fb0" },
    { status: "Interview", color: "#d08a1d" },
    { status: "Rejected", color: "#a8443c" },
];


const MAX_CARDS = 50;

const board = document.getElementById("board");
const searchInput = document.getElementById("search");
const message = document.getElementById("message");

let draggedJobId = null;
let lastRequest = 0;

// Sends a request to the API and returns the JSON response
async function callApi(path, method = "GET", body = null) {
    const options = { method };

    if (body !== null) {
        options.headers = { "Content-Type": "application/json" };
        options.body = JSON.stringify(body);
    }

    const response = await fetch(path, options);

    if (!response.ok) {
        throw new Error(`Request failed (${response.status})`);
    }

    return response.json();
}

function showMessage(text, isError = false) {
    message.textContent = text;
    message.classList.toggle("error", isError);
}


async function loadBoard() {
    lastRequest++;
    const thisRequest = lastRequest;
    const search = searchInput.value.trim();

    try {
        const jobs = await callApi(`/jobs?search=${encodeURIComponent(search)}`);
        const stats = await callApi("/jobs/stats");

        
        if (thisRequest === lastRequest) {
            drawBoard(jobs, stats);
        }
    } catch (error) {
        showMessage(`Could not load jobs. ${error.message}`, true);
    }
}

function drawBoard(jobs, stats) {
    board.replaceChildren();

    for (const column of COLUMNS) {
        const columnJobs = jobs.filter((job) => job.status === column.status);
        const stat = stats.find((item) => item.status === column.status);
        const total = stat ? stat.count : 0;

        board.append(createColumn(column, columnJobs, total));
    }
}

function createColumn(column, jobs, total) {
    const element = document.createElement("section");
    element.className = "column";
    element.style.setProperty("--color", column.color);

    const heading = document.createElement("h2");
    heading.textContent = column.status;

    const count = document.createElement("span");
    count.className = "count";
    count.textContent = jobs.length === total ? total : `${jobs.length} of ${total}`;
    heading.append(count);
    element.append(heading);

    for (const job of jobs.slice(0, MAX_CARDS)) {
        element.append(createCard(job));
    }

    if (jobs.length > MAX_CARDS) {
        const more = document.createElement("p");
        more.className = "more";
        more.textContent = `${jobs.length - MAX_CARDS} more. Use search to narrow the list.`;
        element.append(more);
    }

    
    element.addEventListener("dragover", (event) => {
        event.preventDefault();
        element.classList.add("over");
    });

    element.addEventListener("dragleave", (event) => {
        if (!element.contains(event.relatedTarget)) {
            element.classList.remove("over");
        }
    });

    element.addEventListener("drop", (event) => {
        event.preventDefault();
        element.classList.remove("over");

        if (draggedJobId !== null) {
            changeStatus(draggedJobId, column.status);
        }
    });

    return element;
}

function createCard(job) {
    const card = document.createElement("article");
    card.className = "card";
    card.draggable = true;

    const title = document.createElement("h3");

    
    if (job.url && job.url.startsWith("http")) {
        const link = document.createElement("a");
        link.href = job.url;
        link.target = "_blank";
        link.rel = "noopener";
        link.draggable = false;
        link.textContent = job.title;
        title.append(link);
    } else {
        title.textContent = job.title;
    }

    const company = document.createElement("p");
    company.textContent = job.company;

    
    const select = document.createElement("select");
    select.setAttribute("aria-label", `Status of ${job.title}`);

    for (const column of COLUMNS) {
        const option = document.createElement("option");
        option.textContent = column.status;
        option.selected = column.status === job.status;
        select.append(option);
    }

    select.addEventListener("change", () => changeStatus(job.id, select.value));

    card.addEventListener("dragstart", () => {
        draggedJobId = job.id;
        card.classList.add("dragging");
    });

    card.addEventListener("dragend", () => {
        draggedJobId = null;
        card.classList.remove("dragging");
    });

    card.append(title, company, select);
    return card;
}

async function changeStatus(id, status) {
    try {
        const job = await callApi(`/jobs/${id}/status`, "PATCH", { status });
        showMessage(`${job.title} moved to ${job.status}.`);
    } catch (error) {
        showMessage(`Could not change the status. ${error.message}`, true);
    }

    await loadBoard();
}

searchInput.addEventListener("input", loadBoard);

document.getElementById("import-form").addEventListener("submit", async (event) => {
    event.preventDefault(); 
    const button = event.target.querySelector("button");
    const company = document.getElementById("import-company").value.trim();

    button.disabled = true;
    showMessage(`Importing jobs from ${company}...`);

    try {
        const result = await callApi(`/jobs/import/${encodeURIComponent(company)}`, "POST");
        showMessage(`Added ${result.added} new jobs from ${company}.`);
        await loadBoard();
    } catch (error) {
        showMessage(`Could not import jobs from ${company}. ${error.message}`, true);
    }

    button.disabled = false;
});

document.getElementById("add-form").addEventListener("submit", async (event) => {
    event.preventDefault();

    const newJob = {
        title: document.getElementById("add-title").value.trim(),
        company: document.getElementById("add-company").value.trim(),
        url: document.getElementById("add-url").value.trim() || null,
    };

    try {
        const job = await callApi("/jobs", "POST", newJob);
        showMessage(`Added ${job.title}.`);
        event.target.reset();
        await loadBoard();
    } catch (error) {
        showMessage(`Could not add the job. ${error.message}`, true);
    }
});

loadBoard();

document.getElementById("online-form").addEventListener("submit", async (event) => {
    event.preventDefault();
    const button = event.target.querySelector("button");
    const query = document.getElementById("online-query").value.trim();

    button.disabled = true;
    showMessage(`Searching for ${query}...`);

    try {
        const foundJobs = await callApi(`/jobs/online?q=${encodeURIComponent(query)}`);
        const savedJobs = await callApi("/jobs");
        const savedUrls = savedJobs.map((job) => job.url);

        drawOnlineResults(foundJobs, savedUrls);
        showMessage(`Found ${foundJobs.length} jobs for ${query}.`);
    } catch (error) {
        showMessage(`Could not search for jobs. ${error.message}`, true);
    }

    button.disabled = false;
});

function drawOnlineResults(foundJobs, savedUrls) {
    const list = document.getElementById("online-list");
    list.replaceChildren();

    for (const job of foundJobs) {
        const item = document.createElement("li");

        const link = document.createElement("a");
        link.href = job.applicationLink;
        link.target = "_blank";
        link.rel = "noopener";
        link.textContent = job.title;

        const company = document.createElement("span");
        company.textContent = job.companyName;

        const button = document.createElement("button");
        const isSaved = savedUrls.includes(job.applicationLink);
        button.textContent = isSaved ? "Saved" : "Save";
        button.disabled = isSaved;
        button.addEventListener("click", () => saveOnlineJob(job, button));

        item.append(link, company, button);
        list.append(item);
    }

    document.getElementById("online-results").hidden = foundJobs.length === 0;
}

async function saveOnlineJob(job, button) {
    button.disabled = true;

    try {
        await callApi("/jobs", "POST", {
            title: job.title,
            company: job.companyName,
            url: job.applicationLink,
        });

        button.textContent = "Saved";
        showMessage(`${job.title} saved to your board.`);
        await loadBoard();
    } catch (error) {
        button.disabled = false;
        showMessage(`Could not save the job. ${error.message}`, true);
    }
}