const express = require('express');
const router = express.Router();
const address_service = require('./public.service');


//Controller handle incomming requests, request method and url. Then route it to particular function which handling further processing   
router.get('/', getAll);
module.exports = router;




function getAll(req, res, next) {
    address_service.getAll(req)
        .then(response =>  res.json(response))
        .catch(err => next(err));
}

