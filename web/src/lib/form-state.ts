export type FormState = {
  error?: string;
  message?: string;
  challengeToken?: string;
  sharedKey?: string;
  authenticatorUri?: string;
  recoveryCodes?: string[];
};

export type FormAction = (state: FormState, data: FormData) => Promise<FormState>;
