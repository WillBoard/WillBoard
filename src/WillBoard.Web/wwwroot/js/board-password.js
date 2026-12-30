const passwordConfigurationKey = 'password';

let passwordConfiguration = {
  value: (Math.random() + 1).toString(36).substring(2, 12)
};

if (localStorage.getItem(passwordConfigurationKey) == null) {
  localStorage.setItem(passwordConfigurationKey, JSON.stringify(passwordConfiguration));
}
else {
  passwordConfiguration = JSON.parse(localStorage.getItem(passwordConfigurationKey));
}

function updateValuePasswordConfiguration(event) {
  passwordConfiguration.value = event.currentTarget.value;
  localStorage.setItem(passwordConfigurationKey, JSON.stringify(passwordConfiguration));
  updatePasswordInputs();
}

document.addEventListener('DOMContentLoaded', function (event) {
  document.querySelector('aside .settings').appendChild(createInputSettingElement('Password', passwordConfiguration.value, 'input', updateValuePasswordConfiguration));
  updatePasswordInputs();
});

function updatePasswordInputs() {
  let passwordInputElementCollection = document.querySelectorAll('input[name=password]');
  for (let passwordInputElement of passwordInputElementCollection) {
    passwordInputElement.value = passwordConfiguration.value;
  }
}
