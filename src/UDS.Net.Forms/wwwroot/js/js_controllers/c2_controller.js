import { Controller } from "https://unpkg.com/@hotwired/stimulus/dist/stimulus.js"

export default class extends Controller {
  static targets = [
    "modeSelect",
    "modalitySelect",
    "UDSFormSubmit",
    "formRemoteReason",
    "recall",
    "intrusion"
  ]

  connect() {
    setTimeout(() => {
        this.initializeRecallStates();
    }, 50);
  }

  //look for UDSForm connection, stimulus not reloaded on turbo partial switch
  UDSFormSubmitTargetConnected() {
    //call global javascript method from unobtrusive_custom to reapply disable states
    setInputStates();
    //handle dropdown state on load
    this.HandleDropdowns();
    this.initializeRecallStates();
  }

  ChangeView() {
    if (
        (this.modeSelectTarget.value == 1 || this.modeSelectTarget.value == 2) && this.modalitySelectTarget.value != "")
    {
        this.UDSFormSubmitTarget.click();
    }
  }

  HandleDropdowns() {
    if (this.modeSelectTarget.value == 1) {
      //Disable and default modality dropdown and C2FormFooter remote reason
      this.modalitySelectTarget.value = "";
      this.formRemoteReasonTarget.value = "";
      this.modalitySelectTarget.disabled = true;
      this.formRemoteReasonTarget.disabled = true;
    } else {
      //Enable modality dropdown and C2FormFooter remote reason
      this.modalitySelectTarget.disabled = false;
      this.formRemoteReasonTarget.disabled = false;
    }
  }

  initializeRecallStates() {
      for (const recall of this.recallTargets) {
          const value = recall.value.trim();

          if (value !== "" && Number(value) >= 95 && Number(value) <= 98) {
              this.handleRecallInputs({ target: recall }, false);
              break;
          }
      }
  }



    //#region Rey Auditory Verbal Learning Section
    handleRecallInputs(event, clearValues = true) {
        const currentRecall = event.target;
        const currentIndex = this.recallTargets.indexOf(currentRecall);

        if (currentIndex === -1) return;

        const value = currentRecall.value.trim();
        const numericValue = value === "" ? null : Number(value);

        const currentIntrusion = this.intrusionTargets[currentIndex];
        const nextRecall = this.recallTargets[currentIndex + 1];

        const isValidRecall =
            numericValue !== null &&
            Number.isInteger(numericValue) &&
            numericValue >= 0 &&
            numericValue <= 15;

        if (isValidRecall) {
            if (currentIntrusion) currentIntrusion.disabled = false;
            if (nextRecall) nextRecall.disabled = false;
            return;
        }

        this.disableFrom(currentIndex, clearValues);
    }

    disableFrom(index, clearValues = true) {
        const intrusion = this.intrusionTargets[index];
        if (intrusion) {
            intrusion.disabled = true;
            if (clearValues) intrusion.value = "";
        }

        for (let i = index + 1; i < this.recallTargets.length; i++) {
            this.recallTargets[i].disabled = true;
            if (clearValues) this.recallTargets[i].value = "";

            const nextIntrusion = this.intrusionTargets[i];
            if (nextIntrusion) {
                nextIntrusion.disabled = true;
                if (clearValues) nextIntrusion.value = "";
            }
        }
    }
    //#endregion
}