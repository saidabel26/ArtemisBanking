const { copyFileSync, mkdirSync } = require('node:fs');
const { basename } = require('node:path');

mkdirSync('wwwroot/vendor', { recursive: true });
for (const asset of [
  'bootstrap/dist/css/bootstrap.min.css',
  'bootstrap/dist/js/bootstrap.bundle.min.js',
  'jquery/dist/jquery.min.js',
  'jquery-validation/dist/jquery.validate.min.js',
  'jquery-validation-unobtrusive/dist/jquery.validate.unobtrusive.min.js'
]) {
  copyFileSync('node_modules/' + asset, 'wwwroot/vendor/' + basename(asset));
}
