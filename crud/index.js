let cars = JSON.parse(localStorage.getItem('cars')) || [];
const carForm = document.getElementById('carForm');
const carList = document.getElementById('carList');

function saveCars() {
    localStorage.setItem('cars', JSON.stringify(cars));
}

function renderCars() {
    carList.innerHTML = '';
    cars.forEach((car, index) => {
        carList.innerHTML += 
            <div class="col-md-4">
                <div class="car-card p-3">
                    <h5 class="text-primary">${car.brand} - ${car.model}</h5>
                    <p><strong>Year:</strong> ${car.year}</p>
                    <p><strong>Price:</strong> $${car.price}</p>
                    <p><strong>Fuel:</strong> ${car.fuel}</p>
                    <p><strong>Description:</strong> ${car.description}</p>
                    <div class="mb-3" style="width: 30px; height: 30px; background-color: ${car.color}; border-radius: 50%;"></div>
                    <button class="btn btn-warning btn-sm me-2" onclick="editCar(${index})">Edit</button>
                    <button class="btn btn-danger btn-sm" onclick="deleteCar(${index})">Delete</button>
                </div>
            </div>
        ;
    });
}

carForm.addEventListener('submit', function(e) {
    e.preventDefault();

    const car = {
        model: document.getElementById('model').value,
        brand: document.getElementById('brand').value,
        color: document.getElementById('color').value,
        year: document.getElementById('year').value,
        price: document.getElementById('price').value,
        fuel: document.getElementById('fuel').value,
        description: document.getElementById('description').value,
    };

    if (carForm.dataset.index >= 0) {
        cars[carForm.dataset.index] = car;
        carForm.removeAttribute('data-index');
        document.querySelector('button[type="submit"]').innerText = 'Add Car';
    } else {
        cars.push(car);
    }

    saveCars();
    renderCars();
    carForm.reset();
});

function deleteCar(index) {
    if (confirm('Are you sure you want to delete this car?')) {
        cars.splice(index, 1);
        saveCars();
        renderCars();
    }
}

function editCar(index) {
    const car = cars[index];

    document.getElementById('model').value = car.model;
    document.getElementById('brand').value = car.brand;
    document.getElementById('color').value = car.color;
    document.getElementById('year').value = car.year;
    document.getElementById('price').value = car.price;
    document.getElementById('fuel').value = car.fuel;
    document.getElementById('description').value = car.description;

    carForm.dataset.index = index;
    document.querySelector('button[type="submit"]').innerText = 'Update Car';
}

renderCars();