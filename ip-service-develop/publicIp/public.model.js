const mongoose = require('mongoose');
const Schema = mongoose.Schema;


const schema = new Schema({
    name: { type: String, required: true },
    type: {type:String,required:false,default:""},
    street:{ type:String, required:false},
    city:{ type:Schema.Types.ObjectId,required:false,ref:'city'},
    state:{ type:Schema.Types.ObjectId,required:false,ref:'state'},
    country:{ type:Schema.Types.ObjectId,required:false,ref:'country'},
    status:{ type:Number,required:false} 
});

schema.set('toJSON', { virtuals: true });

module.exports = mongoose.model('public', schema);