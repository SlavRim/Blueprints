using RimWorld;
using Verse;

namespace Blueprints {
#if RW_1_5_OR_GREATER
    public class Dialog_NameBlueprint: Dialog_Rename<Blueprint> {
        public Dialog_NameBlueprint(Blueprint renaming) : base(renaming) {
        }
#else
    // Before 1.5, Dialog_Rename is not generic: it edits curName and calls SetName.
    public class Dialog_NameBlueprint: Dialog_Rename {
        private readonly Blueprint renaming;

        public Dialog_NameBlueprint(Blueprint renaming) {
            this.renaming = renaming;
            curName = renaming.name;
        }

        protected override void SetName(string name) {
            renaming.name = name;
        }
#endif

        protected override int MaxNameLength => 24;

        protected override AcceptanceReport NameIsValid(string newName) {
            // always ok if we didn't change anything
            if (newName == renaming.name) {
                return true;
            }

            // otherwise check for used symbols and uniqueness
            AcceptanceReport validName = Blueprint.IsValidBlueprintName( newName );
            if (!validName.Accepted) {
                return validName;
            }

            // finally, if we're renaming an already exported blueprint, check if the new name doesn't already exist
            if (renaming.exported && !BlueprintController.TryRenameFile(renaming, newName)) {
                return new AcceptanceReport(
                    "Fluffy.Blueprints.ExportedBlueprintWithThatNameAlreadyExists".Translate(newName));
            }

            // if all checks are passed, return true.
            return true;
        }

    }
}
