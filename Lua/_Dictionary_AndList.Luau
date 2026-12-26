local _List_Dictionary = {};
_List_Dictionary.__index = _List_Dictionary;

-- !strict 


--- Create one New List<T> where T is a Data type
--- @Param List <T> The First Data to put in the List
--- @Param ... <T> The Other Data to put in the List
--- @Return <List<T>> A new List with all the Data
function _List_Dictionary:List<T>(List: {T}, ...: T): {T}
	local new_List: {T} = {};

	for _, element in List do
		table.insert(new_List, element);
	end;

	for _, element in {...} do
		table.insert(new_List, element);
	end;

	return new_List;
end;

--- Add a new Data to the List
---@param Require the original list to add Elements to

function _List_Dictionary:AddList<T> (List: {T}, New_Elements : {T})
	for _, Value in New_Elements do
		table.insert(List, Value);
	end;
end;

	--- Remove data from the Start of the list
	---@param Require the original list to Errase Elements to

function _List_Dictionary:Errase_FromStart_List<T> (List : {T}, NumberOfData : number)
	local _Count = #List;
	
	for i = 1, math.min(NumberOfData, _Count) do 
		table.remove(List, 1);
	end;
end;

	--- Remove data from the end of the list
	---@param Require the original list to Errase Elements to


function _List_Dictionary:Errase_FromEnd_List<T> (List : {T}, NumberOfData : number)
	local _count = #List; 
	
	for i = 1, math.min(_count, NumberOfData) do
		table.remove(List); 
	end;
end;

	--- Remove data from a range in the list
	---@param Require the original list to Errase Elements to

function _List_Dictionary:Errase_FromRange_List<T> (List : {T}, StartIndex : number, NumberOfData : number )
	
	local _Count = #List; 
	
	if StartIndex < 1 or StartIndex > _Count then 
		return; 
	end;
	
	local _Amounth = math.min(NumberOfData, _Count - StartIndex + 1); 
	
	for i = 1, _Amounth do 
		table.remove(List, StartIndex);
	end;
	
end;

---Generic Sort of the List
---@param Require the List
---@param Require the List sort Specification

function _List_Dictionary:LinQ_Sort<T>(List : {T}, Compare : ((T,T) -> boolean))
	
	table.sort(List, Compare); 
	
end;

---The Dictionary is a Structure recive one Key and store the data inside untile that key appear, afther that happen it's open the Value to be view
---@param Require the Tkey and the Tvalue has Generic key and value

function _List_Dictionary:Dictionary<TKey, TValue>(): {[TKey]: TValue}
	
	local new_Dictionary: {[TKey]: TValue} = {};
	
	return new_Dictionary;
	
end;

--- Open and Add date to a Dictionary
function _List_Dictionary:AddDictionary<TKey, TValue>(
	
	Dictionary: {[TKey]: TValue},
	New_Elements: {[TKey]: TValue}
)
	
	for Key, Value in New_Elements do
		Dictionary[Key] = Value;
	end;
end;

--- Open and Errase the data from a Diccionary

function _List_Dictionary:RemoveDictionary<TKey, TValue>(
	Dictionary: {[TKey]: TValue},
	Key: TKey
)
	Dictionary[Key] = nil;
end;

---Open and give the Value of the Dictionary

function _List_Dictionary:ContainsKey<TKey, TValue>(
	Dictionary: {[TKey]: TValue},
	Key: TKey
): boolean
	return Dictionary[Key] ~= nil;
end;


---Open and Return the Value of the Dictionary
function _List_Dictionary:GetValue<TKey, TValue>(
	Dictionary: {[TKey]: TValue},
	Key: TKey
): TValue?
	return Dictionary[Key];
end;

---Clear a dictionary

function _List_Dictionary:ClearDictionary<TKey, TValue>(
	Dictionary: {[TKey]: TValue}
)
	table.clear(Dictionary);
end;

---Give the Amount of Elements in the Dictionary

function _List_Dictionary:CountDictionary<TKey, TValue>(
	
	Dictionary: {[TKey]: TValue}
): number
	local _Count = 0;

	for _ in Dictionary do
		_Count += 1;
	end;

	return _Count;
end;

return _List_Dictionary; 
