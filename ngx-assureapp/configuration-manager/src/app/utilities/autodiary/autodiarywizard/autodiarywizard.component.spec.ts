import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { AutoDiaryWizardComponent } from './autodiarywizard.component';

describe('AutoDiaryWizardComponent', () => {
  let component: AutoDiaryWizardComponent;
  let fixture: ComponentFixture<AutoDiaryWizardComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [AutoDiaryWizardComponent]
    })
      .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AutoDiaryWizardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
