using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp2.Models;
using WindowsFormsApp2.Repos;
using WindowsFormsApp2.Repos.Interfaces;

namespace WindowsFormsApp2.Repos
{
    public class StateRepo:IStateRepo
    {
        private List<State> _states;
        public StateRepo()
        {
            _states = new List<State>();
            _states.Add(new State { id = 1, Name = "HAryana"});
            _states.Add(new State { id = 2, Name = "Punjab"});
            _states.Add(new State { id = 3, Name = "Rajasthan"});
        }
        public void DeleteState(int id)
        { 
            var existingState = _states.FirstOrDefault(s => s.id == id);
            if (existingState != null)
            { 
                _states.Remove(existingState);
            }
        }

        public List<State> GetAllStates()
        { 
            return _states;
        }

        public State GetStateById(int id)
        { 
            return _states.FirstOrDefault(_s => _s.id == id);        
        }

        public void SaveState(State state)
        {
            throw new NotImplementedException();
        }

        public void UpdateState(State state)
        { 
            var existingState = _states.FirstOrDefault(s => s.id == state.id);
            if (existingState != null)
            {
                existingState.Name = state.Name;
            }
            else
            {
                throw new Exception("State not found");
            }
        }
    }
}
