//const database = require('../_helpers/db');
//const address = database.Address;

module.exports = {
    getAll,
  
};

/***********************************************************************************
To get all records from requested database table
function return array of object from collection  
************************************************************************************/
async function getAll(request) {
     
    let pip =   request.connection.remoteAddress;
    return { ip:pip};

    
}

/************************************************************************************ 
To get single record by id (primary key).
Function takes one paramter (id) and returns a single object or empty array if not found
*************************************************************************************/







